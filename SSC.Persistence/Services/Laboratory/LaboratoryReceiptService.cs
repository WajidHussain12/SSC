using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.Interfaces.Geofencing;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Laboratory
{
    public sealed class LaboratoryReceiptService : ILaboratoryReceiptService
    {
        private static readonly BmuRiderAssignmentStatus[] VisibleAssignmentStatuses =
        {
            BmuRiderAssignmentStatus.DepartedToLab,
            BmuRiderAssignmentStatus.ArrivedAtLab,
            BmuRiderAssignmentStatus.Delivered,
            BmuRiderAssignmentStatus.LabConfirmationInProgress,
            BmuRiderAssignmentStatus.LabConfirmed
        };

        private readonly ApplicationDbContext _context;
        private readonly IGeoFenceValidationService _geoFenceValidationService;

        public LaboratoryReceiptService(
            ApplicationDbContext context,
            IGeoFenceValidationService geoFenceValidationService)
        {
            _context = context;
            _geoFenceValidationService = geoFenceValidationService;
        }

        public async Task<Result<IReadOnlyList<LabReceiptSummaryDto>>> GetPendingReceiptsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, mutation: false, cancellationToken);
            if (!scope.Success)
            {
                return Result<IReadOnlyList<LabReceiptSummaryDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var assignments = await AssignmentQuery(asTracking: false)
                .Where(assignment => VisibleAssignmentStatuses.Contains(assignment.Status))
                .Where(assignment => !scope.LaboratoryId.HasValue || assignment.LaboratoryId == scope.LaboratoryId.Value)
                .OrderByDescending(assignment => assignment.ArrivedAtLabAt ?? assignment.DepartedToLabAt ?? assignment.AssignedAt)
                .ToListAsync(cancellationToken);

            var assignmentIds = assignments.Select(assignment => assignment.Id).ToArray();
            var receivings = await _context.LaboratorySampleReceivings
                .AsNoTracking()
                .Include(receiving => receiving.Items)
                .Where(receiving => receiving.BmuRiderAssignmentId.HasValue &&
                                    assignmentIds.Contains(receiving.BmuRiderAssignmentId.Value))
                .ToListAsync(cancellationToken);
            var receivingMap = receivings
                .Where(receiving => receiving.BmuRiderAssignmentId.HasValue)
                .ToDictionary(receiving => receiving.BmuRiderAssignmentId!.Value);

            var result = assignments
                .Select(assignment =>
                {
                    receivingMap.TryGetValue(assignment.Id, out var receiving);
                    return ToSummaryDto(assignment, receiving);
                })
                .ToList();

            return Result<IReadOnlyList<LabReceiptSummaryDto>>.Ok(result);
        }

        public async Task<Result<LabReceiptDetailsDto>> GetReceiptDetailsAsync(
            Guid currentUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedAssignmentAsync(
                currentUserId,
                assignmentId,
                mutation: false,
                asTracking: false,
                cancellationToken);

            if (!loaded.Success || loaded.Assignment is null)
            {
                return Result<LabReceiptDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var receiving = await GetReceivingAsync(assignmentId, asTracking: false, cancellationToken);
            return Result<LabReceiptDetailsDto>.Ok(ToDetailsDto(loaded.Assignment, receiving));
        }

        public async Task<Result<LabReceiptDetailsDto>> ScanReceiptAsync(
            Guid currentUserId,
            Guid assignmentId,
            ScanLabSampleReceiptRequest request,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedAssignmentAsync(
                currentUserId,
                assignmentId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Assignment is null)
            {
                return Result<LabReceiptDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var assignment = loaded.Assignment;
            if (!CanReceive(assignment.Status))
            {
                return Result<LabReceiptDetailsDto>.Fail("Assignment has not reached lab receipt stage.", statusCode: 400);
            }

            var barcodeValue = request.BarcodeValue?.Trim();
            var cnNumber = request.CNNumber?.Trim();
            var assignmentItem = assignment.Items.FirstOrDefault(item =>
                (!string.IsNullOrWhiteSpace(barcodeValue) &&
                 item.SampleBarcode.BarcodeValue == barcodeValue) ||
                (!string.IsNullOrWhiteSpace(cnNumber) &&
                 item.SampleBarcode.CNNumber == cnNumber));

            if (assignmentItem is null)
            {
                return Result<LabReceiptDetailsDto>.Fail("Barcode/CN is not part of this lab assignment.", statusCode: 404);
            }

            if (!assignmentItem.PickupScannedAt.HasValue)
            {
                return Result<LabReceiptDetailsDto>.Fail("Barcode/CN has not been picked up by the rider.", statusCode: 400);
            }

            var duplicateScan = await _context.SampleBarcodeScanHistories.AnyAsync(
                scan => scan.SampleBarcodeId == assignmentItem.SampleBarcodeId &&
                        scan.ScanStage == SampleScanStage.LabReceipt,
                cancellationToken);

            if (duplicateScan)
            {
                return Result<LabReceiptDetailsDto>.Fail("Barcode/CN is already scanned at lab receipt.", statusCode: 409);
            }

            var geoValidation = await ValidateLabGeofenceAsync(
                assignment,
                assignmentItem.SampleTicketId,
                request.Latitude,
                request.Longitude,
                request.AccuracyMeters,
                request.Platform,
                request.CapturedAt,
                cancellationToken);
            if (!geoValidation.Success)
            {
                return Result<LabReceiptDetailsDto>.Fail(geoValidation.Message, geoValidation.Errors, geoValidation.StatusCode);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var receiving = await EnsureReceivingAsync(assignment, currentUserId, cancellationToken);
            var now = request.CapturedAt ?? DateTimeOffset.UtcNow;

            var existingReceivingItem = receiving.Items.FirstOrDefault(
                item => item.SampleBarcodeId == assignmentItem.SampleBarcodeId);
            if (existingReceivingItem is not null)
            {
                return Result<LabReceiptDetailsDto>.Fail("Barcode/CN already has a lab receipt condition.", statusCode: 409);
            }

            var receivingItem = new LaboratorySampleReceivingItem
            {
                LaboratorySampleReceiving = receiving,
                SampleTicketId = assignmentItem.SampleTicketId,
                SampleBarcodeId = assignmentItem.SampleBarcodeId,
                BarcodeValue = assignmentItem.SampleBarcode.BarcodeValue,
                CNNumber = assignmentItem.SampleBarcode.CNNumber,
                Condition = LabSampleCondition.Received,
                ReceivedAt = now,
                ReceivedByUserId = currentUserId,
                Remarks = NormalizeOptional(request.Remarks)
            };

            AddReceivingItem(receiving, receivingItem);
            ApplyItemResolution(
                assignmentItem,
                LabSampleCondition.Received,
                currentUserId,
                now,
                request.Remarks,
                addHistory: true);

            assignment.Status = BmuRiderAssignmentStatus.LabConfirmationInProgress;
            receiving.Status = LabReceivingStatus.InProgress;

            _context.SampleBarcodeScanHistories.Add(new SampleBarcodeScanHistory
            {
                SampleBarcodeId = assignmentItem.SampleBarcodeId,
                SampleTicketId = assignmentItem.SampleTicketId,
                BarcodeValue = assignmentItem.SampleBarcode.BarcodeValue,
                CNNumber = assignmentItem.SampleBarcode.CNNumber,
                ScanStage = SampleScanStage.LabReceipt,
                ScanSource = request.ScanSource,
                ScanResult = ScanResult.Success,
                ScannedByUserId = currentUserId,
                RiderId = assignment.RiderId,
                BmuId = assignment.BmuId,
                LaboratoryId = assignment.LaboratoryId,
                ScannedAt = now,
                DeviceIdentifier = request.DeviceIdentifier ?? request.ClientActionId,
                Remarks = NormalizeOptional(request.Remarks)
            });

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetReceiptDetailsAsync(currentUserId, assignmentId, cancellationToken);
        }

        public async Task<Result<LabReceiptDetailsDto>> MarkItemConditionAsync(
            Guid currentUserId,
            Guid assignmentId,
            MarkLabReceiptItemConditionRequest request,
            CancellationToken cancellationToken = default)
        {
            return await SetConditionAsync(
                currentUserId,
                assignmentId,
                request.SampleBarcodeId,
                request.Condition,
                request.Remarks,
                manual: false,
                cancellationToken);
        }

        public async Task<Result<LabReceiptDetailsDto>> ManualConfirmAsync(
            Guid currentUserId,
            Guid assignmentId,
            ManualLabReceiptConfirmationRequest request,
            CancellationToken cancellationToken = default)
        {
            return await SetConditionAsync(
                currentUserId,
                assignmentId,
                request.SampleBarcodeId,
                request.Condition,
                request.Remarks,
                manual: true,
                cancellationToken);
        }

        public async Task<Result<LabReceiptDetailsDto>> CompleteReceiptAsync(
            Guid currentUserId,
            Guid assignmentId,
            CompleteLabReceiptRequest? request = null,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedAssignmentAsync(
                currentUserId,
                assignmentId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Assignment is null)
            {
                return Result<LabReceiptDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var assignment = loaded.Assignment;
            var receiving = await GetReceivingAsync(assignmentId, asTracking: true, cancellationToken);

            if (receiving is null)
            {
                return Result<LabReceiptDetailsDto>.Fail("No lab receipt activity exists for this assignment.", statusCode: 400);
            }

            var resolvedBarcodeIds = receiving.Items.Select(item => item.SampleBarcodeId).ToHashSet();
            var unresolvedCount = assignment.Items.Count(item => !resolvedBarcodeIds.Contains(item.SampleBarcodeId));

            if (unresolvedCount > 0)
            {
                return Result<LabReceiptDetailsDto>.Fail("Lab receipt cannot complete until every assigned sample is resolved.", statusCode: 400);
            }

            var firstTicketId = assignment.Items
                .OrderBy(item => item.CreatedAt)
                .Select(item => item.SampleTicketId)
                .FirstOrDefault();
            var geoValidation = await ValidateLabGeofenceAsync(
                assignment,
                firstTicketId == Guid.Empty ? null : firstTicketId,
                request?.Latitude,
                request?.Longitude,
                request?.AccuracyMeters,
                request?.Platform ?? "Web",
                request?.CapturedAt,
                cancellationToken);
            if (!geoValidation.Success)
            {
                return Result<LabReceiptDetailsDto>.Fail(geoValidation.Message, geoValidation.Errors, geoValidation.StatusCode);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var now = request?.CapturedAt ?? DateTimeOffset.UtcNow;
            var hasIssues = receiving.Items.Any(item => item.Condition != LabSampleCondition.Received);

            receiving.Status = hasIssues
                ? LabReceivingStatus.CompletedWithIssues
                : LabReceivingStatus.Received;
            assignment.Status = hasIssues
                ? BmuRiderAssignmentStatus.IssueReported
                : BmuRiderAssignmentStatus.LabConfirmed;
            assignment.LabConfirmedAt = now;
            assignment.TimingStatus = CalculateTimingStatus(assignment, now);

            if (assignment.RiderJourney is not null)
            {
                assignment.RiderJourney.Status = JourneyStatus.LabConfirmed;
                assignment.RiderJourney.LabConfirmedAt = now;
                assignment.RiderJourney.TimingStatus = assignment.TimingStatus;
                assignment.RiderJourney.DurationMinutes = assignment.DepartedToLabAt.HasValue
                    ? (int)Math.Ceiling(((assignment.ArrivedAtLabAt ?? now) - assignment.DepartedToLabAt.Value).TotalMinutes)
                    : assignment.RiderJourney.DurationMinutes;
            }

            foreach (var ticketGroup in assignment.Items.GroupBy(item => item.SampleTicketId))
            {
                var ticket = ticketGroup.First().SampleTicket;
                var oldStatus = ticket.Status;
                var ticketHasIssue = receiving.Items.Any(item =>
                    item.SampleTicketId == ticket.Id && item.Condition != LabSampleCondition.Received);
                ticket.Status = ticketHasIssue ? SampleStatus.IssueReported : SampleStatus.ReceivedByLab;

                if (oldStatus != ticket.Status)
                {
                    _context.SampleStatusHistories.Add(new SampleStatusHistory
                    {
                        SampleTicketId = ticket.Id,
                        OldStatus = oldStatus,
                        NewStatus = ticket.Status,
                        ChangedByUserId = currentUserId,
                        ChangedAt = now,
                        Remarks = hasIssues
                            ? "Lab receipt completed with issue conditions."
                            : "Lab receipt completed."
                    });
                }
            }

            foreach (var pickupRequest in assignment.PickupRequests.Where(item => !item.IsCancelled))
            {
                pickupRequest.Status = hasIssues
                    ? PickupRequestStatus.IssueReported
                    : PickupRequestStatus.LabConfirmed;
                pickupRequest.LabConfirmedAt ??= now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetReceiptDetailsAsync(currentUserId, assignmentId, cancellationToken);
        }

        private async Task<Result<LabReceiptDetailsDto>> SetConditionAsync(
            Guid currentUserId,
            Guid assignmentId,
            Guid sampleBarcodeId,
            LabSampleCondition condition,
            string? remarks,
            bool manual,
            CancellationToken cancellationToken)
        {
            if (condition != LabSampleCondition.Received && string.IsNullOrWhiteSpace(remarks))
            {
                return Result<LabReceiptDetailsDto>.Fail("Remarks are required for missing, damaged, leaked, broken, rejected, or other issue samples.", statusCode: 400);
            }

            var loaded = await LoadAuthorizedAssignmentAsync(
                currentUserId,
                assignmentId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Assignment is null)
            {
                return Result<LabReceiptDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var assignment = loaded.Assignment;
            if (!CanReceive(assignment.Status))
            {
                return Result<LabReceiptDetailsDto>.Fail("Assignment has not reached lab receipt stage.", statusCode: 400);
            }

            var assignmentItem = assignment.Items.FirstOrDefault(item => item.SampleBarcodeId == sampleBarcodeId);
            if (assignmentItem is null)
            {
                return Result<LabReceiptDetailsDto>.Fail("Sample barcode is not part of this assignment.", statusCode: 404);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var receiving = await EnsureReceivingAsync(assignment, currentUserId, cancellationToken);
            var now = DateTimeOffset.UtcNow;
            var receivingItem = receiving.Items.FirstOrDefault(item => item.SampleBarcodeId == sampleBarcodeId);

            if (receivingItem is null)
            {
                receivingItem = new LaboratorySampleReceivingItem
                {
                    LaboratorySampleReceiving = receiving,
                    SampleTicketId = assignmentItem.SampleTicketId,
                    SampleBarcodeId = assignmentItem.SampleBarcodeId,
                    BarcodeValue = assignmentItem.SampleBarcode.BarcodeValue,
                    CNNumber = assignmentItem.SampleBarcode.CNNumber
                };
                AddReceivingItem(receiving, receivingItem);
            }

            receivingItem.Condition = condition;
            receivingItem.ReceivedAt = now;
            receivingItem.ReceivedByUserId = currentUserId;
            receivingItem.Remarks = NormalizeOptional(remarks);

            ApplyItemResolution(
                assignmentItem,
                condition,
                currentUserId,
                now,
                manual ? $"Manual confirmation: {remarks}" : remarks,
                addHistory: true);

            if (condition != LabSampleCondition.Received)
            {
                AddIssueFeedback(assignmentItem, receivingItem, condition, currentUserId, now, remarks);
            }

            assignment.Status = BmuRiderAssignmentStatus.LabConfirmationInProgress;
            receiving.Status = LabReceivingStatus.InProgress;

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetReceiptDetailsAsync(currentUserId, assignmentId, cancellationToken);
        }

        private async Task<LaboratorySampleReceiving> EnsureReceivingAsync(
            BmuRiderAssignment assignment,
            Guid receivedByUserId,
            CancellationToken cancellationToken)
        {
            var receiving = await GetReceivingAsync(assignment.Id, asTracking: true, cancellationToken);

            if (receiving is not null)
            {
                return receiving;
            }

            receiving = new LaboratorySampleReceiving
            {
                ReceivingNumber = GenerateReference("RCV"),
                LaboratoryId = assignment.LaboratoryId,
                BmuRiderAssignmentId = assignment.Id,
                RiderId = assignment.RiderId,
                RiderUserId = assignment.RiderUserId,
                ReceivedByUserId = receivedByUserId,
                ReceivedAt = DateTimeOffset.UtcNow,
                Status = LabReceivingStatus.Pending
            };

            _context.LaboratorySampleReceivings.Add(receiving);
            return receiving;
        }

        private void AddReceivingItem(
            LaboratorySampleReceiving receiving,
            LaboratorySampleReceivingItem receivingItem)
        {
            receivingItem.LaboratorySampleReceivingId = receiving.Id;
            _context.LaboratorySampleReceivingItems.Add(receivingItem);
        }

        private void ApplyItemResolution(
            BmuRiderAssignmentItem item,
            LabSampleCondition condition,
            Guid changedByUserId,
            DateTimeOffset changedAt,
            string? remarks,
            bool addHistory)
        {
            var oldTicketStatus = item.SampleTicket.Status;
            item.LabReceivedAt = changedAt;
            var resolvedStatus = condition switch
            {
                LabSampleCondition.Received => SampleStatus.ReceivedByLab,
                LabSampleCondition.Missing => SampleStatus.Missing,
                LabSampleCondition.Damaged => SampleStatus.Damaged,
                LabSampleCondition.Leaked => SampleStatus.Leaked,
                LabSampleCondition.Broken => SampleStatus.Broken,
                LabSampleCondition.Rejected => SampleStatus.Rejected,
                _ => SampleStatus.OtherIssue
            };
            item.Status = resolvedStatus;
            item.SampleTicket.Status = resolvedStatus;
            item.SampleBarcode.CurrentSampleStatus = resolvedStatus;
            item.SampleBarcode.BarcodeStatus = condition switch
            {
                LabSampleCondition.Received => BarcodeStatus.ReceivedAtLab,
                LabSampleCondition.Missing => BarcodeStatus.Missing,
                LabSampleCondition.Damaged => BarcodeStatus.Damaged,
                LabSampleCondition.Leaked => BarcodeStatus.Leaked,
                LabSampleCondition.Broken => BarcodeStatus.Broken,
                LabSampleCondition.Rejected => BarcodeStatus.Rejected,
                LabSampleCondition.Other => BarcodeStatus.OtherIssue,
                _ => BarcodeStatus.ReceivedAtLab
            };
            item.Remarks = NormalizeOptional(remarks);

            if (addHistory && oldTicketStatus != resolvedStatus)
            {
                _context.SampleStatusHistories.Add(new SampleStatusHistory
                {
                    SampleTicketId = item.SampleTicketId,
                    OldStatus = oldTicketStatus,
                    NewStatus = resolvedStatus,
                    ChangedByUserId = changedByUserId,
                    ChangedAt = changedAt,
                    Remarks = NormalizeOptional(remarks) ?? $"Lab marked sample as {condition}."
                });
            }
        }

        private void AddIssueFeedback(
            BmuRiderAssignmentItem assignmentItem,
            LaboratorySampleReceivingItem receivingItem,
            LabSampleCondition condition,
            Guid reportedByUserId,
            DateTimeOffset reportedAt,
            string? remarks)
        {
            var issueType = condition switch
            {
                LabSampleCondition.Damaged => SampleIssueType.Damaged,
                LabSampleCondition.Leaked => SampleIssueType.Leaked,
                LabSampleCondition.Broken => SampleIssueType.Broken,
                LabSampleCondition.Rejected => SampleIssueType.Rejected,
                LabSampleCondition.Missing => SampleIssueType.Missing,
                _ => SampleIssueType.Other
            };

            _context.SampleIssueFeedbacks.Add(new SampleIssueFeedback
            {
                SampleTicketId = assignmentItem.SampleTicketId,
                SampleBarcodeId = assignmentItem.SampleBarcodeId,
                LaboratorySampleReceivingItem = receivingItem,
                IssueType = issueType,
                Remarks = NormalizeOptional(remarks) ?? condition.ToString(),
                ReportedByUserId = reportedByUserId,
                ReportedAt = reportedAt
            });
        }

        private async Task<Result> ValidateLabGeofenceAsync(
            BmuRiderAssignment assignment,
            Guid? sampleTicketId,
            decimal? latitude,
            decimal? longitude,
            decimal? accuracyMeters,
            string platform,
            DateTimeOffset? capturedAt,
            CancellationToken cancellationToken)
        {
            var validation = await _geoFenceValidationService.ValidateAndLogAsync(
                new GeoValidationRequestDto
                {
                    AssignmentId = assignment.Id,
                    SampleTicketId = sampleTicketId,
                    RiderId = assignment.RiderId,
                    EventType = GeoFenceEventType.LabConfirmation,
                    TargetEntityType = GeoFenceEntityType.Lab,
                    TargetEntityId = assignment.LaboratoryId,
                    Latitude = latitude,
                    Longitude = longitude,
                    AccuracyMeters = accuracyMeters,
                    Platform = platform,
                    CapturedAt = capturedAt
                },
                cancellationToken);

            return validation.CanProceed
                ? Result.Ok(validation.Message)
                : Result.Fail(validation.Message, statusCode: 400);
        }

        private async Task<AssignmentLoadResult> LoadAuthorizedAssignmentAsync(
            Guid currentUserId,
            Guid assignmentId,
            bool mutation,
            bool asTracking,
            CancellationToken cancellationToken)
        {
            var scope = await ResolveScopeAsync(currentUserId, mutation, cancellationToken);
            if (!scope.Success)
            {
                return AssignmentLoadResult.Fail(scope.Message, scope.StatusCode);
            }

            var assignment = await AssignmentQuery(asTracking)
                .FirstOrDefaultAsync(assignment => assignment.Id == assignmentId, cancellationToken);

            if (assignment is null)
            {
                return AssignmentLoadResult.Fail("Assignment was not found.", 404);
            }

            if (scope.LaboratoryId.HasValue && assignment.LaboratoryId != scope.LaboratoryId.Value)
            {
                return AssignmentLoadResult.Fail("You cannot access receipts for another laboratory.", 403);
            }

            return AssignmentLoadResult.Ok(assignment);
        }

        private async Task<LaboratorySampleReceiving?> GetReceivingAsync(
            Guid assignmentId,
            bool asTracking,
            CancellationToken cancellationToken)
        {
            var query = _context.LaboratorySampleReceivings
                .Include(receiving => receiving.Items)
                .Where(receiving => receiving.BmuRiderAssignmentId == assignmentId);

            if (!asTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        private IQueryable<BmuRiderAssignment> AssignmentQuery(bool asTracking)
        {
            var query = _context.BmuRiderAssignments
                .Include(assignment => assignment.Rider)
                .Include(assignment => assignment.Bmu)
                .Include(assignment => assignment.Laboratory)
                .Include(assignment => assignment.RiderJourney)
                .Include(assignment => assignment.PickupRequests)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleTicket)
                        .ThenInclude(ticket => ticket.Patient)
                .AsQueryable();

            return asTracking ? query : query.AsNoTracking();
        }

        private async Task<LabScopeResult> ResolveScopeAsync(
            Guid currentUserId,
            bool mutation,
            CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return LabScopeResult.Fail("Active user profile was not found.", 403);
            }

            if (profile.UserType == UserType.Admin)
            {
                return LabScopeResult.Ok(null);
            }

            if (profile.UserType == UserType.ProjectManager)
            {
                return mutation
                    ? LabScopeResult.Fail("Project Manager can view lab receipts but cannot confirm them.", 403)
                    : LabScopeResult.Ok(null);
            }

            if (profile.UserType != UserType.LabStaff)
            {
                return LabScopeResult.Fail("Only Lab Staff can perform lab receipt operations.", 403);
            }

            if (!profile.LaboratoryId.HasValue)
            {
                return LabScopeResult.Fail("Lab Staff user is not assigned to a laboratory.", 403);
            }

            return LabScopeResult.Ok(profile.LaboratoryId);
        }

        private static bool CanReceive(BmuRiderAssignmentStatus status)
        {
            return status is BmuRiderAssignmentStatus.DepartedToLab
                or BmuRiderAssignmentStatus.ArrivedAtLab
                or BmuRiderAssignmentStatus.Delivered
                or BmuRiderAssignmentStatus.LabConfirmationInProgress;
        }

        private static DeliveryTimingStatus CalculateTimingStatus(BmuRiderAssignment assignment, DateTimeOffset confirmedAt)
        {
            if (!assignment.TargetDeliveryDeadline.HasValue)
            {
                return assignment.TimingStatus == DeliveryTimingStatus.Pending
                    ? DeliveryTimingStatus.NotApplicable
                    : assignment.TimingStatus;
            }

            var actual = assignment.ArrivedAtLabAt ?? confirmedAt;
            return actual <= assignment.TargetDeliveryDeadline.Value
                ? DeliveryTimingStatus.OnTime
                : DeliveryTimingStatus.Delayed;
        }

        private static LabReceiptDetailsDto ToDetailsDto(
            BmuRiderAssignment assignment,
            LaboratorySampleReceiving? receiving)
        {
            var receivingItemMap = receiving?.Items.ToDictionary(item => item.SampleBarcodeId)
                                   ?? new Dictionary<Guid, LaboratorySampleReceivingItem>();

            return new LabReceiptDetailsDto
            {
                Summary = ToSummaryDto(assignment, receiving),
                Items = assignment.Items
                    .OrderBy(item => item.SampleBarcode.CNNumber)
                    .Select(item =>
                    {
                        receivingItemMap.TryGetValue(item.SampleBarcodeId, out var receivingItem);

                        return new LabReceiptItemDto
                        {
                            AssignmentItemId = item.Id,
                            ReceivingItemId = receivingItem?.Id,
                            SampleBarcodeId = item.SampleBarcodeId,
                            BarcodeValue = item.SampleBarcode.BarcodeValue,
                            CNNumber = item.SampleBarcode.CNNumber,
                            PatientName = item.SampleTicket.Patient.FullName,
                            AssignmentItemStatus = item.Status,
                            Condition = receivingItem?.Condition,
                            LabReceivedAt = receivingItem?.ReceivedAt ?? item.LabReceivedAt,
                            Remarks = receivingItem?.Remarks ?? item.Remarks,
                            IsResolved = receivingItem is not null
                        };
                    })
                    .ToList()
            };
        }

        private static LabReceiptSummaryDto ToSummaryDto(
            BmuRiderAssignment assignment,
            LaboratorySampleReceiving? receiving)
        {
            var resolvedCount = receiving?.Items.Count ?? 0;
            var issueCount = receiving?.Items.Count(item => item.Condition != LabSampleCondition.Received) ?? 0;
            var total = assignment.Items.Count;

            return new LabReceiptSummaryDto
            {
                AssignmentId = assignment.Id,
                ReceivingId = receiving?.Id,
                AssignmentNumber = assignment.AssignmentNumber,
                ReceivingNumber = receiving?.ReceivingNumber,
                RiderName = assignment.Rider.FullName,
                BmuName = assignment.Bmu.Name,
                LaboratoryName = assignment.Laboratory.Name,
                TotalSamples = total,
                ReceivedCount = receiving?.Items.Count(item => item.Condition == LabSampleCondition.Received) ?? 0,
                PendingCount = Math.Max(total - resolvedCount, 0),
                IssueCount = issueCount,
                AssignmentStatus = assignment.Status,
                ReceivingStatus = receiving?.Status ?? LabReceivingStatus.Pending,
                ArrivalTime = assignment.ArrivedAtLabAt ?? assignment.DepartedToLabAt,
                LabConfirmedAt = assignment.LabConfirmedAt
            };
        }

        private static string GenerateReference(string prefix)
        {
            return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..(prefix.Length + 1 + 17 + 1 + 8)];
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private sealed class LabScopeResult : Result
        {
            public Guid? LaboratoryId { get; init; }

            public static LabScopeResult Ok(Guid? laboratoryId)
            {
                return new LabScopeResult
                {
                    Success = true,
                    StatusCode = 200,
                    LaboratoryId = laboratoryId
                };
            }

            public static LabScopeResult Fail(string message, int statusCode)
            {
                return new LabScopeResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }

        private sealed class AssignmentLoadResult : Result
        {
            public BmuRiderAssignment? Assignment { get; init; }

            public static AssignmentLoadResult Ok(BmuRiderAssignment assignment)
            {
                return new AssignmentLoadResult
                {
                    Success = true,
                    StatusCode = 200,
                    Assignment = assignment
                };
            }

            public static AssignmentLoadResult Fail(string message, int statusCode)
            {
                return new AssignmentLoadResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
