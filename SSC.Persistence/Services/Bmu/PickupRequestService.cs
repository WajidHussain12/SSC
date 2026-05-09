using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Bmu
{
    public sealed class PickupRequestService : IPickupRequestService
    {
        private static readonly BmuRiderAssignmentStatus[] PrePickupAssignmentStatuses =
        {
            BmuRiderAssignmentStatus.Assigned,
            BmuRiderAssignmentStatus.StartedPickup,
            BmuRiderAssignmentStatus.PickupRequested
        };

        private readonly ApplicationDbContext _context;

        public PickupRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PickupRequestDto>> CreateAsync(
            Guid currentUserId,
            CreatePickupRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<PickupRequestDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var bmuId = scope.IsAdminOrProjectManager && request.BmuId.HasValue
                ? request.BmuId.Value
                : scope.BmuId;

            if (!bmuId.HasValue)
            {
                return Result<PickupRequestDto>.Fail("BMU is required.", statusCode: 400);
            }

            if (!scope.IsAdminOrProjectManager && bmuId != scope.BmuId)
            {
                return Result<PickupRequestDto>.Fail("You can create pickup requests only for your own BMU.", statusCode: 403);
            }

            if (!string.IsNullOrWhiteSpace(request.ClientActionId))
            {
                var existing = await RequestQuery()
                    .FirstOrDefaultAsync(item => item.ClientActionId == request.ClientActionId, cancellationToken);
                if (existing is not null)
                {
                    return Result<PickupRequestDto>.Ok(await ToDtoAsync(existing, cancellationToken), "Duplicate client action ignored.");
                }
            }

            var bmu = await _context.Bmus
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == bmuId.Value && item.IsActive && !item.IsDeleted, cancellationToken);
            if (bmu is null)
            {
                return Result<PickupRequestDto>.Fail("BMU was not found.", statusCode: 404);
            }

            var labId = request.LabId ?? bmu.ConnectedLaboratoryId;
            var now = DateTimeOffset.UtcNow;
            var pickupRequest = new PickupRequest
            {
                RequestNumber = GenerateReference("PUR"),
                BmuId = bmu.Id,
                LaboratoryId = labId,
                RequestedByUserId = currentUserId,
                RequestedAt = request.RequestedAt ?? now,
                Status = PickupRequestStatus.PickupRequested,
                IsUrgent = request.IsUrgent,
                Remarks = request.Remarks,
                Platform = request.Platform,
                ClientActionId = request.ClientActionId,
                IdempotencyKey = request.IdempotencyKey
            };

            _context.PickupRequests.Add(pickupRequest);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<PickupRequestDto>.Ok(await ToDtoAsync(pickupRequest, cancellationToken));
        }

        public async Task<Result<IReadOnlyList<PickupRequestDto>>> GetOwnBmuRequestsAsync(
            Guid currentUserId,
            PickupRequestFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowAdmin: true);
            if (!scope.Success)
            {
                return Result<IReadOnlyList<PickupRequestDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var query = ApplyFilters(RequestQuery(), filter);
            if (!scope.IsAdminOrProjectManager)
            {
                query = query.Where(item => item.BmuId == scope.BmuId);
            }

            var requests = await ApplyPaging(query, filter)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PickupRequestDto>>.Ok(await ToDtosAsync(requests, cancellationToken));
        }

        public async Task<Result<PickupRequestDetailDto>> GetDetailsAsync(
            Guid currentUserId,
            Guid pickupRequestId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowAdmin: true, allowProjectManager: true);
            if (!scope.Success)
            {
                return Result<PickupRequestDetailDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var query = RequestQuery().Where(item => item.Id == pickupRequestId);
            if (!scope.IsAdminOrProjectManager)
            {
                query = query.Where(item => item.BmuId == scope.BmuId);
            }

            var pickupRequest = await query.FirstOrDefaultAsync(cancellationToken);
            if (pickupRequest is null)
            {
                return Result<PickupRequestDetailDto>.Fail("Pickup request was not found.", statusCode: 404);
            }

            return Result<PickupRequestDetailDto>.Ok(await ToDetailDtoAsync(pickupRequest, cancellationToken));
        }

        public Task<Result<PickupRequestDto>> CancelByBmuAsync(
            Guid currentUserId,
            Guid pickupRequestId,
            CancelPickupRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return CancelRequestAsync(currentUserId, pickupRequestId, request, requireBmuScope: true, cancellationToken);
        }

        public async Task<Result<IReadOnlyList<PickupRequestDto>>> GetProjectManagerQueueAsync(
            Guid currentUserId,
            PickupRequestFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: true, allowAdmin: true);
            if (!scope.Success || !scope.IsAdminOrProjectManager)
            {
                return Result<IReadOnlyList<PickupRequestDto>>.Fail("Only Admin or Project Manager can view pickup queue.", statusCode: 403);
            }

            var query = ApplyFilters(RequestQuery(), filter);
            if (string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(item => item.Status != PickupRequestStatus.Cancelled &&
                                            item.Status != PickupRequestStatus.Completed);
            }

            var requests = await ApplyPaging(query, filter)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PickupRequestDto>>.Ok(await ToDtosAsync(requests, cancellationToken));
        }

        public async Task<Result<IReadOnlyList<AvailableRiderDto>>> GetAvailableRidersAsync(
            Guid currentUserId,
            Guid? bmuId,
            Guid? labId,
            bool includeBusy,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: true, allowAdmin: true);
            if (!scope.Success || !scope.IsAdminOrProjectManager)
            {
                return Result<IReadOnlyList<AvailableRiderDto>>.Fail("Only Admin or Project Manager can view available riders.", statusCode: 403);
            }

            var activeCounts = _context.BmuRiderAssignments
                .AsNoTracking()
                .Where(assignment => assignment.Status != BmuRiderAssignmentStatus.Cancelled &&
                                     assignment.Status != BmuRiderAssignmentStatus.Completed &&
                                     !assignment.IsDeleted)
                .GroupBy(assignment => assignment.RiderId)
                .Select(group => new { RiderId = group.Key, Count = group.Count() });

            var riders = await _context.Riders
                .AsNoTracking()
                .Where(rider => rider.IsActive && !rider.IsDeleted)
                .GroupJoin(
                    activeCounts,
                    rider => rider.Id,
                    count => count.RiderId,
                    (rider, counts) => new { Rider = rider, ActiveCount = counts.Select(x => x.Count).FirstOrDefault() })
                .Where(item => includeBusy || item.ActiveCount == 0)
                .OrderBy(item => item.Rider.FullName)
                .Select(item => new AvailableRiderDto
                {
                    RiderId = item.Rider.Id,
                    RiderName = item.Rider.FullName,
                    RiderCode = item.Rider.Id.ToString(),
                    ActiveAssignmentCount = item.ActiveCount,
                    AvailabilityStatus = item.ActiveCount == 0 ? "Available" : "Busy"
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<AvailableRiderDto>>.Ok(riders);
        }

        public async Task<Result<AssignmentResultDto>> AssignAsync(
            Guid currentUserId,
            AssignPickupRequestsDto request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: true, allowAdmin: true);
            if (!scope.Success || !scope.IsAdminOrProjectManager)
            {
                return Result<AssignmentResultDto>.Fail("Only Admin or Project Manager can assign pickup requests.", statusCode: 403);
            }

            var rider = await _context.Riders
                .FirstOrDefaultAsync(item => item.Id == request.RiderId && item.IsActive && !item.IsDeleted, cancellationToken);
            if (rider is null)
            {
                return Result<AssignmentResultDto>.Fail("Rider was not found.", statusCode: 404);
            }

            var pickupRequests = await GetRequestsForAssignmentAsync(request, cancellationToken);
            if (pickupRequests.Count == 0)
            {
                return Result<AssignmentResultDto>.Fail("No pickup requests were available for assignment.", statusCode: 400);
            }

            var now = DateTimeOffset.UtcNow;
            var assignments = new List<BmuRiderAssignment>();
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            foreach (var pickupRequest in pickupRequests)
            {
                if (!CanAssign(pickupRequest.Status))
                {
                    return Result<AssignmentResultDto>.Fail($"Pickup request {pickupRequest.RequestNumber} is not assignable.", statusCode: 409);
                }

                var labId = request.LabId ?? pickupRequest.LaboratoryId;
                if (!labId.HasValue)
                {
                    return Result<AssignmentResultDto>.Fail("Laboratory is required before assignment.", statusCode: 400);
                }

                var assignment = new BmuRiderAssignment
                {
                    AssignmentNumber = GenerateReference("ASN"),
                    RiderId = rider.Id,
                    RiderUserId = rider.RiderUserId,
                    BmuId = pickupRequest.BmuId,
                    LaboratoryId = labId.Value,
                    AssignedByProjectManagerUserId = currentUserId,
                    AssignedAt = request.AssignmentDate ?? now,
                    Status = BmuRiderAssignmentStatus.Assigned
                };

                var pendingBarcodes = await GetAssignableBarcodesAsync(pickupRequest.BmuId, labId.Value, cancellationToken);
                foreach (var barcode in pendingBarcodes)
                {
                    assignment.Items.Add(new BmuRiderAssignmentItem
                    {
                        SampleTicketId = barcode.SampleTicketId,
                        SampleBarcodeId = barcode.Id,
                        Status = SampleStatus.AssignedToRider
                    });
                    barcode.CurrentSampleStatus = SampleStatus.AssignedToRider;
                    barcode.BarcodeStatus = BarcodeStatus.Assigned;
                    barcode.SampleTicket.Status = SampleStatus.AssignedToRider;
                }

                pickupRequest.Status = PickupRequestStatus.Assigned;
                pickupRequest.AssignedAt = assignment.AssignedAt;
                pickupRequest.BmuRiderAssignment = assignment;

                _context.BmuRiderAssignments.Add(assignment);
                _context.BmuRiderAssignmentHistories.Add(CreateHistory(
                    assignment,
                    pickupRequest.Id,
                    AssignmentHistoryActionType.Assigned,
                    null,
                    BmuRiderAssignmentStatus.Assigned.ToString(),
                    request.Remarks ?? "Pickup request assigned.",
                    currentUserId,
                    scope.RoleName,
                    request.Platform));

                assignments.Add(assignment);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<AssignmentResultDto>.Ok(new AssignmentResultDto
            {
                Assignments = assignments.Select(ToAssignmentDto).ToList(),
                PickupRequests = await ToDtosAsync(pickupRequests, cancellationToken)
            });
        }

        public async Task<Result<AssignmentResultDto>> ModifyAssignmentAsync(
            Guid currentUserId,
            Guid assignmentId,
            ModifyPickupAssignmentDto request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: true, allowAdmin: true);
            if (!scope.Success || !scope.IsAdminOrProjectManager)
            {
                return Result<AssignmentResultDto>.Fail("Only Admin or Project Manager can modify assignments.", statusCode: 403);
            }

            var assignment = await _context.BmuRiderAssignments
                .Include(item => item.Rider)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(item => item.Items)
                    .ThenInclude(item => item.SampleTicket)
                        .ThenInclude(ticket => ticket.Patient)
                .FirstOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);

            if (assignment is null)
            {
                return Result<AssignmentResultDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (!PrePickupAssignmentStatuses.Contains(assignment.Status))
            {
                return Result<AssignmentResultDto>.Fail("Assignment cannot be modified after pickup has started.", statusCode: 409);
            }

            var oldRiderId = assignment.RiderId;
            var oldStatus = assignment.Status.ToString();
            if (request.NewRiderId.HasValue && request.NewRiderId != assignment.RiderId)
            {
                var rider = await _context.Riders.FirstOrDefaultAsync(item => item.Id == request.NewRiderId && item.IsActive && !item.IsDeleted, cancellationToken);
                if (rider is null)
                {
                    return Result<AssignmentResultDto>.Fail("New rider was not found.", statusCode: 404);
                }

                assignment.RiderId = rider.Id;
                assignment.RiderUserId = rider.RiderUserId;
            }

            if (request.LabId.HasValue)
            {
                assignment.LaboratoryId = request.LabId.Value;
            }

            _context.BmuRiderAssignmentHistories.Add(CreateHistory(
                assignment,
                null,
                AssignmentHistoryActionType.EmergencyModified,
                oldStatus,
                assignment.Status.ToString(),
                request.Reason,
                currentUserId,
                scope.RoleName,
                request.Platform,
                oldRiderId,
                assignment.RiderId));

            await _context.SaveChangesAsync(cancellationToken);

            return Result<AssignmentResultDto>.Ok(new AssignmentResultDto
            {
                Assignments = new[] { ToAssignmentDto(assignment) }
            });
        }

        public Task<Result<PickupRequestDto>> CancelByProjectManagerAsync(
            Guid currentUserId,
            Guid pickupRequestId,
            CancelPickupRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return CancelRequestAsync(currentUserId, pickupRequestId, request, requireBmuScope: false, cancellationToken);
        }

        public async Task<Result<AssignmentResultDto>> CancelAssignmentAsync(
            Guid currentUserId,
            Guid assignmentId,
            CancelPickupRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: true, allowAdmin: true);
            if (!scope.Success || !scope.IsAdminOrProjectManager)
            {
                return Result<AssignmentResultDto>.Fail("Only Admin or Project Manager can cancel assignments.", statusCode: 403);
            }

            var assignment = await _context.BmuRiderAssignments
                .Include(item => item.Rider)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(item => item.Items)
                    .ThenInclude(item => item.SampleTicket)
                        .ThenInclude(ticket => ticket.Patient)
                .FirstOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);

            if (assignment is null)
            {
                return Result<AssignmentResultDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (!PrePickupAssignmentStatuses.Contains(assignment.Status))
            {
                return Result<AssignmentResultDto>.Fail("Assignment cannot be cancelled after pickup.", statusCode: 409);
            }

            var oldStatus = assignment.Status.ToString();
            var now = DateTimeOffset.UtcNow;
            assignment.Status = BmuRiderAssignmentStatus.Cancelled;

            foreach (var item in assignment.Items)
            {
                item.Status = SampleStatus.Cancelled;
                item.Remarks = request.Reason;
            }

            var pickupRequests = await _context.PickupRequests
                .Where(item => item.BmuRiderAssignmentId == assignment.Id)
                .ToListAsync(cancellationToken);
            foreach (var pickupRequest in pickupRequests)
            {
                pickupRequest.Status = PickupRequestStatus.Cancelled;
                pickupRequest.IsCancelled = true;
                pickupRequest.CancelledAt = now;
                pickupRequest.CancelledByUserId = currentUserId;
                pickupRequest.CancellationRole = scope.RoleName;
                pickupRequest.CancellationReason = request.Reason;
            }

            _context.BmuRiderAssignmentHistories.Add(CreateHistory(
                assignment,
                null,
                AssignmentHistoryActionType.Cancelled,
                oldStatus,
                assignment.Status.ToString(),
                request.Reason,
                currentUserId,
                scope.RoleName,
                request.Platform));

            await _context.SaveChangesAsync(cancellationToken);

            return Result<AssignmentResultDto>.Ok(new AssignmentResultDto
            {
                Assignments = new[] { ToAssignmentDto(assignment) },
                PickupRequests = await ToDtosAsync(pickupRequests, cancellationToken)
            });
        }

        private async Task<Result<PickupRequestDto>> CancelRequestAsync(
            Guid currentUserId,
            Guid pickupRequestId,
            CancelPickupRequestDto request,
            bool requireBmuScope,
            CancellationToken cancellationToken)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken, allowProjectManager: !requireBmuScope, allowAdmin: true);
            if (!scope.Success)
            {
                return Result<PickupRequestDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var pickupRequest = await RequestQuery()
                .FirstOrDefaultAsync(item => item.Id == pickupRequestId, cancellationToken);
            if (pickupRequest is null)
            {
                return Result<PickupRequestDto>.Fail("Pickup request was not found.", statusCode: 404);
            }

            if (requireBmuScope && pickupRequest.BmuId != scope.BmuId && !scope.IsAdminOrProjectManager)
            {
                return Result<PickupRequestDto>.Fail("You can cancel only your own BMU pickup requests.", statusCode: 403);
            }

            if (!CanCancel(pickupRequest.Status))
            {
                return Result<PickupRequestDto>.Fail("Pickup request cannot be cancelled after pickup.", statusCode: 409);
            }

            var oldStatus = pickupRequest.Status.ToString();
            var now = DateTimeOffset.UtcNow;
            pickupRequest.Status = PickupRequestStatus.Cancelled;
            pickupRequest.IsCancelled = true;
            pickupRequest.CancelledAt = now;
            pickupRequest.CancelledByUserId = currentUserId;
            pickupRequest.CancellationRole = scope.RoleName;
            pickupRequest.CancellationReason = request.Reason;

            if (pickupRequest.BmuRiderAssignment is not null &&
                PrePickupAssignmentStatuses.Contains(pickupRequest.BmuRiderAssignment.Status))
            {
                pickupRequest.BmuRiderAssignment.Status = BmuRiderAssignmentStatus.Cancelled;
                _context.BmuRiderAssignmentHistories.Add(CreateHistory(
                    pickupRequest.BmuRiderAssignment,
                    pickupRequest.Id,
                    AssignmentHistoryActionType.Cancelled,
                    oldStatus,
                    PickupRequestStatus.Cancelled.ToString(),
                    request.Reason,
                    currentUserId,
                    scope.RoleName,
                    request.Platform));
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<PickupRequestDto>.Ok(await ToDtoAsync(pickupRequest, cancellationToken));
        }

        private IQueryable<PickupRequest> RequestQuery()
        {
            return _context.PickupRequests
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment!.Rider)
                .Where(item => !item.IsDeleted);
        }

        private static IQueryable<PickupRequest> ApplyFilters(
            IQueryable<PickupRequest> query,
            PickupRequestFilterDto filter)
        {
            if (filter.DateFrom.HasValue)
            {
                query = query.Where(item => item.RequestedAt >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(item => item.RequestedAt <= filter.DateTo.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status) &&
                Enum.TryParse<PickupRequestStatus>(filter.Status, true, out var status))
            {
                query = query.Where(item => item.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item => item.RequestNumber.Contains(search) ||
                                            item.Bmu.Name.Contains(search) ||
                                            (item.Bmu.Code != null && item.Bmu.Code.Contains(search)) ||
                                            (item.Laboratory != null && item.Laboratory.Name.Contains(search)));
            }

            return query.OrderByDescending(item => item.RequestedAt);
        }

        private static IQueryable<PickupRequest> ApplyPaging(IQueryable<PickupRequest> query, PickupRequestFilterDto filter)
        {
            var page = filter.Page <= 0 ? 1 : filter.Page;
            var pageSize = filter.PageSize <= 0 ? 25 : Math.Min(filter.PageSize, 100);
            return query.Skip((page - 1) * pageSize).Take(pageSize);
        }

        private async Task<IReadOnlyList<PickupRequest>> GetRequestsForAssignmentAsync(
            AssignPickupRequestsDto request,
            CancellationToken cancellationToken)
        {
            if (request.PickupRequestIds.Count > 0)
            {
                return await RequestQuery()
                    .Where(item => request.PickupRequestIds.Contains(item.Id))
                    .ToListAsync(cancellationToken);
            }

            return await RequestQuery()
                .Where(item => request.BmuIds.Contains(item.BmuId) &&
                               item.Status == PickupRequestStatus.PickupRequested)
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<SampleBarcode>> GetAssignableBarcodesAsync(
            Guid bmuId,
            Guid labId,
            CancellationToken cancellationToken)
        {
            var activeAssignmentBarcodeIds = _context.BmuRiderAssignmentItems
                .AsNoTracking()
                .Where(item => !item.IsDeleted &&
                               item.BmuRiderAssignment.Status != BmuRiderAssignmentStatus.Cancelled &&
                               item.BmuRiderAssignment.Status != BmuRiderAssignmentStatus.Completed)
                .Select(item => item.SampleBarcodeId);

            return await _context.SampleBarcodes
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Where(item => item.SampleTicket.BmuId == bmuId &&
                               item.SampleTicket.LaboratoryId == labId &&
                               item.SampleTicket.Status == SampleStatus.PendingPickup &&
                               !activeAssignmentBarcodeIds.Contains(item.Id))
                .ToListAsync(cancellationToken);
        }

        private static bool CanAssign(PickupRequestStatus status)
        {
            return status is PickupRequestStatus.PickupRequested or PickupRequestStatus.Assigned;
        }

        private static bool CanCancel(PickupRequestStatus status)
        {
            return status is PickupRequestStatus.PickupRequested or PickupRequestStatus.Assigned;
        }

        private async Task<WorkflowScope> ResolveScopeAsync(
            Guid userId,
            CancellationToken cancellationToken,
            bool allowAdmin = false,
            bool allowProjectManager = false)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.UserId == userId && item.IsActive && !item.IsDeleted, cancellationToken);

            if (profile is null)
            {
                return WorkflowScope.Fail("Active user profile was not found.", 403);
            }

            if (allowAdmin && profile.UserType == UserType.Admin)
            {
                return WorkflowScope.Ok(profile.UserType, null, true);
            }

            if (allowProjectManager && profile.UserType == UserType.ProjectManager)
            {
                return WorkflowScope.Ok(profile.UserType, null, true);
            }

            if (profile.UserType is UserType.BmuStaff or UserType.BmuAdmin)
            {
                return profile.BmuId.HasValue
                    ? WorkflowScope.Ok(profile.UserType, profile.BmuId.Value, false)
                    : WorkflowScope.Fail("User is not assigned to a BMU.", 403);
            }

            return WorkflowScope.Fail("This operation is not available for your role.", 403);
        }

        private async Task<IReadOnlyList<PickupRequestDto>> ToDtosAsync(
            IReadOnlyList<PickupRequest> requests,
            CancellationToken cancellationToken)
        {
            var result = new List<PickupRequestDto>();
            foreach (var request in requests)
            {
                result.Add(await ToDtoAsync(request, cancellationToken));
            }

            return result;
        }

        private async Task<PickupRequestDto> ToDtoAsync(PickupRequest request, CancellationToken cancellationToken)
        {
            var pendingSampleCount = await _context.SampleBarcodes
                .AsNoTracking()
                .CountAsync(item => item.SampleTicket.BmuId == request.BmuId &&
                                    (!request.LaboratoryId.HasValue || item.SampleTicket.LaboratoryId == request.LaboratoryId) &&
                                    item.SampleTicket.Status == SampleStatus.PendingPickup,
                    cancellationToken);

            return new PickupRequestDto
            {
                Id = request.Id,
                RequestNumber = request.RequestNumber,
                BmuId = request.BmuId,
                BmuName = request.Bmu?.Name ?? string.Empty,
                BmuCode = request.Bmu?.Code,
                LabId = request.LaboratoryId,
                LabName = request.Laboratory?.Name,
                RequestedAt = request.RequestedAt,
                Status = request.Status,
                IsUrgent = request.IsUrgent,
                Remarks = request.Remarks,
                PendingSampleCount = pendingSampleCount,
                AssignmentId = request.BmuRiderAssignmentId,
                AssignedRiderName = request.BmuRiderAssignment?.Rider?.FullName,
                AssignedAt = request.AssignedAt,
                CancelledAt = request.CancelledAt,
                CancellationReason = request.CancellationReason
            };
        }

        private async Task<PickupRequestDetailDto> ToDetailDtoAsync(PickupRequest request, CancellationToken cancellationToken)
        {
            var baseDto = await ToDtoAsync(request, cancellationToken);
            var samples = await _context.SampleBarcodes
                .AsNoTracking()
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Where(item => item.SampleTicket.BmuId == request.BmuId &&
                               (!request.LaboratoryId.HasValue || item.SampleTicket.LaboratoryId == request.LaboratoryId))
                .OrderBy(item => item.CNNumber)
                .Take(100)
                .Select(item => new PickupRequestSampleDto
                {
                    SampleTicketId = item.SampleTicketId,
                    SampleBarcodeId = item.Id,
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.BarcodeValue,
                    CNNumber = item.CNNumber,
                    PatientName = item.Patient.FullName,
                    Status = item.CurrentSampleStatus
                })
                .ToListAsync(cancellationToken);

            var history = await _context.BmuRiderAssignmentHistories
                .AsNoTracking()
                .Where(item => item.PickupRequestId == request.Id)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => new PickupRequestHistoryDto
                {
                    CreatedAt = item.CreatedAt,
                    ActionType = item.ActionType.ToString(),
                    OldStatus = item.OldStatus,
                    NewStatus = item.NewStatus,
                    Reason = item.Reason,
                    PerformedByRole = item.PerformedByRole
                })
                .ToListAsync(cancellationToken);

            return new PickupRequestDetailDto
            {
                Id = baseDto.Id,
                RequestNumber = baseDto.RequestNumber,
                BmuId = baseDto.BmuId,
                BmuName = baseDto.BmuName,
                BmuCode = baseDto.BmuCode,
                LabId = baseDto.LabId,
                LabName = baseDto.LabName,
                RequestedAt = baseDto.RequestedAt,
                Status = baseDto.Status,
                IsUrgent = baseDto.IsUrgent,
                Remarks = baseDto.Remarks,
                PendingSampleCount = baseDto.PendingSampleCount,
                AssignmentId = baseDto.AssignmentId,
                AssignedRiderName = baseDto.AssignedRiderName,
                AssignedAt = baseDto.AssignedAt,
                CancelledAt = baseDto.CancelledAt,
                CancellationReason = baseDto.CancellationReason,
                Samples = samples,
                History = history
            };
        }

        private static BmuRiderAssignmentHistory CreateHistory(
            BmuRiderAssignment assignment,
            Guid? pickupRequestId,
            AssignmentHistoryActionType actionType,
            string? oldStatus,
            string? newStatus,
            string? reason,
            Guid performedByUserId,
            string performedByRole,
            WorkflowPlatform platform,
            Guid? oldRiderId = null,
            Guid? newRiderId = null)
        {
            return new BmuRiderAssignmentHistory
            {
                BmuRiderAssignment = assignment,
                PickupRequestId = pickupRequestId,
                RiderId = assignment.RiderId,
                BmuId = assignment.BmuId,
                LaboratoryId = assignment.LaboratoryId,
                OldRiderId = oldRiderId,
                NewRiderId = newRiderId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ActionType = actionType,
                Reason = reason,
                PerformedByUserId = performedByUserId,
                PerformedByRole = performedByRole,
                Platform = platform
            };
        }

        private static BmuRiderAssignmentDto ToAssignmentDto(BmuRiderAssignment assignment)
        {
            return new BmuRiderAssignmentDto
            {
                Id = assignment.Id,
                AssignmentNumber = assignment.AssignmentNumber,
                RiderName = assignment.Rider?.FullName ?? string.Empty,
                BmuName = assignment.Bmu?.Name ?? string.Empty,
                LaboratoryName = assignment.Laboratory?.Name ?? string.Empty,
                Status = assignment.Status,
                AssignedAt = assignment.AssignedAt,
                StartedAt = assignment.StartedAt,
                PickupCompletedAt = assignment.PickupCompletedAt,
                DepartedToLabAt = assignment.DepartedToLabAt,
                ArrivedAtLabAt = assignment.ArrivedAtLabAt,
                TotalItems = assignment.Items.Count,
                PickupScannedItems = assignment.Items.Count(item => item.PickupScannedAt.HasValue),
                TargetDeliveryMinutes = assignment.TargetDeliveryMinutes,
                TargetDeliveryDeadline = assignment.TargetDeliveryDeadline,
                TimingStatus = assignment.TimingStatus,
                Items = assignment.Items
                    .Select(item => new BmuRiderAssignmentItemDto
                    {
                        Id = item.Id,
                        SampleBarcodeId = item.SampleBarcodeId,
                        BarcodeValue = item.SampleBarcode?.BarcodeValue ?? string.Empty,
                        CNNumber = item.SampleBarcode?.CNNumber ?? string.Empty,
                        PatientName = item.SampleTicket?.Patient?.FullName ?? string.Empty,
                        Status = item.Status,
                        PickupScannedAt = item.PickupScannedAt
                    })
                    .ToList()
            };
        }

        private static string GenerateReference(string prefix)
        {
            return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..(prefix.Length + 1 + 17 + 1 + 8)];
        }

        private sealed class WorkflowScope : Result
        {
            public UserType UserType { get; init; }
            public Guid? BmuId { get; init; }
            public bool IsAdminOrProjectManager { get; init; }
            public string RoleName => UserType switch
            {
                UserType.Admin => "Admin",
                UserType.ProjectManager => "Project Manager",
                UserType.BmuAdmin => "BMU Admin",
                UserType.BmuStaff => "BMU Staff",
                _ => UserType.ToString()
            };

            public static WorkflowScope Ok(UserType userType, Guid? bmuId, bool isAdminOrProjectManager)
            {
                return new WorkflowScope
                {
                    Success = true,
                    StatusCode = 200,
                    UserType = userType,
                    BmuId = bmuId,
                    IsAdminOrProjectManager = isAdminOrProjectManager
                };
            }

            public static WorkflowScope Fail(string message, int statusCode)
            {
                return new WorkflowScope
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
