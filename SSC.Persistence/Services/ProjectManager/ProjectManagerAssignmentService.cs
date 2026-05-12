using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.Interfaces.ProjectManager;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.ProjectManager
{
    public sealed class ProjectManagerAssignmentService : IProjectManagerAssignmentService
    {
        private static readonly BmuRiderAssignmentStatus[] ActiveStatuses =
        {
            BmuRiderAssignmentStatus.Assigned,
            BmuRiderAssignmentStatus.StartedPickup,
            BmuRiderAssignmentStatus.AtBmu,
            BmuRiderAssignmentStatus.PickupScanning,
            BmuRiderAssignmentStatus.PickupCompleted,
            BmuRiderAssignmentStatus.DepartedToLab,
            BmuRiderAssignmentStatus.ArrivedAtLab,
            BmuRiderAssignmentStatus.LabConfirmationInProgress
        };

        private readonly ApplicationDbContext _context;

        public ProjectManagerAssignmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> GetAssignmentsAsync(CancellationToken cancellationToken = default)
        {
            var assignments = await AssignmentQuery()
                .OrderByDescending(assignment => assignment.AssignedAt)
                .Take(200)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<BmuRiderAssignmentDto>>.Ok(assignments.Select(ToDto).ToList());
        }

        public async Task<Result<BmuRiderAssignmentDto>> GetAssignmentDetailsAsync(Guid assignmentId, CancellationToken cancellationToken = default)
        {
            var assignment = await AssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);

            return assignment is null
                ? Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404)
                : Result<BmuRiderAssignmentDto>.Ok(ToDto(assignment));
        }

        public async Task<Result<IReadOnlyList<BmuPendingSampleSummaryDto>>> GetBmusWithPendingSamplesAsync(CancellationToken cancellationToken = default)
        {
            var activeAssignedBarcodeIds = await _context.BmuRiderAssignmentItems
                .AsNoTracking()
                .Where(item => ActiveStatuses.Contains(item.BmuRiderAssignment.Status))
                .Select(item => item.SampleBarcodeId)
                .ToListAsync(cancellationToken);

            var pending = await _context.SampleBarcodes
                .AsNoTracking()
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                        .ThenInclude(bmu => bmu.ConnectedLaboratory)
                .Where(item => item.CurrentSampleStatus == SampleStatus.PendingPickup &&
                               !activeAssignedBarcodeIds.Contains(item.Id))
                .GroupBy(item => new
                {
                    item.SampleTicket.BmuId,
                    BmuName = item.SampleTicket.Bmu.Name,
                    item.SampleTicket.Bmu.ConnectedLaboratoryId,
                    ConnectedLaboratoryName = item.SampleTicket.Bmu.ConnectedLaboratory == null
                        ? null
                        : item.SampleTicket.Bmu.ConnectedLaboratory.Name
                })
                .Select(group => new BmuPendingSampleSummaryDto
                {
                    BmuId = group.Key.BmuId,
                    BmuName = group.Key.BmuName,
                    PendingTickets = group.Select(item => item.SampleTicketId).Distinct().Count(),
                    PendingBarcodes = group.Count(),
                    ConnectedLaboratoryId = group.Key.ConnectedLaboratoryId,
                    ConnectedLaboratoryName = group.Key.ConnectedLaboratoryName
                })
                .OrderBy(item => item.BmuName)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<BmuPendingSampleSummaryDto>>.Ok(pending);
        }

        public async Task<Result<IReadOnlyList<ActiveRiderDto>>> GetActiveRidersAsync(CancellationToken cancellationToken = default)
        {
            var riders = await _context.Riders
                .AsNoTracking()
                .Where(rider => rider.IsActive && !rider.IsDeleted)
                .OrderBy(rider => rider.FullName)
                .Select(rider => new ActiveRiderDto
                {
                    RiderId = rider.Id,
                    RiderUserId = rider.RiderUserId,
                    FullName = rider.FullName,
                    ContactNumber = rider.ContactNumber
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<ActiveRiderDto>>.Ok(riders);
        }

        public async Task<Result<BmuRiderAssignmentDto>> CreateAssignmentAsync(
            Guid projectManagerUserId,
            CreateBmuRiderAssignmentRequest request,
            CancellationToken cancellationToken = default)
        {
            var rider = await _context.Riders.FirstOrDefaultAsync(
                item => item.Id == request.RiderId && item.IsActive && !item.IsDeleted,
                cancellationToken);

            if (rider is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Active rider was not found.", statusCode: 404);
            }

            if (!await _context.Bmus.AnyAsync(item => item.Id == request.BmuId && item.IsActive, cancellationToken))
            {
                return Result<BmuRiderAssignmentDto>.Fail("BMU was not found.", statusCode: 404);
            }

            if (!await _context.Laboratories.AnyAsync(item => item.Id == request.LaboratoryId && item.IsActive, cancellationToken))
            {
                return Result<BmuRiderAssignmentDto>.Fail("Laboratory was not found.", statusCode: 404);
            }

            // BRD §5.2: Project Manager can assign multiple BMUs to one rider.
            // We only block creating a duplicate active assignment for the *same* (rider, BMU) pair to avoid
            // racing the same pickup queue twice; the rider may otherwise hold several active BMU pickups
            // in parallel (e.g. two BMUs en route to the same lab on a single trip).
            var hasDuplicateActiveAssignment = await _context.BmuRiderAssignments.AnyAsync(
                item => item.RiderId == request.RiderId &&
                        item.BmuId == request.BmuId &&
                        ActiveStatuses.Contains(item.Status),
                cancellationToken);

            if (hasDuplicateActiveAssignment)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Rider already has an active assignment for this BMU.", statusCode: 409);
            }

            var activeAssignedBarcodeIds = await _context.BmuRiderAssignmentItems
                .Where(item => ActiveStatuses.Contains(item.BmuRiderAssignment.Status))
                .Select(item => item.SampleBarcodeId)
                .ToListAsync(cancellationToken);

            var pendingBarcodes = await _context.SampleBarcodes
                .Include(item => item.SampleTicket)
                .Where(item => item.SampleTicket.BmuId == request.BmuId &&
                               item.CurrentSampleStatus == SampleStatus.PendingPickup &&
                               !activeAssignedBarcodeIds.Contains(item.Id))
                .ToListAsync(cancellationToken);

            if (pendingBarcodes.Count == 0)
            {
                return Result<BmuRiderAssignmentDto>.Fail("BMU has no pending samples for assignment.", statusCode: 400);
            }

            var targetMinutes = await _context.TargetDeliveryTimes
                .AsNoTracking()
                .Where(item => item.BmuId == request.BmuId &&
                               item.LaboratoryId == request.LaboratoryId &&
                               item.IsActive &&
                               !item.IsDeleted &&
                               (item.EffectiveTo == null || item.EffectiveTo > DateTimeOffset.UtcNow))
                .OrderByDescending(item => item.EffectiveFrom)
                .Select(item => (int?)item.TargetMinutes)
                .FirstOrDefaultAsync(cancellationToken);

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = DateTimeOffset.UtcNow;
            var assignment = new BmuRiderAssignment
            {
                AssignmentNumber = GenerateReference("ASN"),
                RiderId = rider.Id,
                RiderUserId = rider.RiderUserId,
                BmuId = request.BmuId,
                LaboratoryId = request.LaboratoryId,
                AssignedByProjectManagerUserId = projectManagerUserId,
                AssignedAt = now,
                Status = BmuRiderAssignmentStatus.Assigned,
                IsAutoAssigned = request.IsAutoAssigned,
                AutoAssignmentRuleId = request.AutoAssignmentRuleId,
                TargetDeliveryMinutes = targetMinutes
            };

            _context.BmuRiderAssignments.Add(assignment);

            foreach (var barcode in pendingBarcodes)
            {
                _context.BmuRiderAssignmentItems.Add(new BmuRiderAssignmentItem
                {
                    BmuRiderAssignment = assignment,
                    SampleTicketId = barcode.SampleTicketId,
                    SampleBarcodeId = barcode.Id,
                    Status = SampleStatus.AssignedToRider
                });

                barcode.CurrentSampleStatus = SampleStatus.AssignedToRider;
                barcode.BarcodeStatus = BarcodeStatus.AssignedToPatient;
                barcode.SampleTicket.Status = SampleStatus.AssignedToRider;

                _context.SampleStatusHistories.Add(new SampleStatusHistory
                {
                    SampleTicketId = barcode.SampleTicketId,
                    OldStatus = SampleStatus.PendingPickup,
                    NewStatus = SampleStatus.AssignedToRider,
                    ChangedByUserId = projectManagerUserId,
                    ChangedAt = now,
                    Remarks = $"Assigned to rider {rider.FullName}."
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetAssignmentDetailsAsync(assignment.Id, cancellationToken);
        }

        public async Task<Result<IReadOnlyList<TargetDeliveryTimeDto>>> GetTargetTimesAsync(CancellationToken cancellationToken = default)
        {
            var rows = await _context.TargetDeliveryTimes
                .AsNoTracking()
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .OrderBy(item => item.Bmu.Name)
                .ThenBy(item => item.Laboratory.Name)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TargetDeliveryTimeDto>>.Ok(rows.Select(ToTargetDto).ToList());
        }

        public async Task<Result<TargetDeliveryTimeDto>> SaveTargetTimeAsync(
            SaveTargetDeliveryTimeRequest request,
            CancellationToken cancellationToken = default)
        {
            TargetDeliveryTime? target;
            if (request.Id.HasValue)
            {
                target = await _context.TargetDeliveryTimes.FirstOrDefaultAsync(item => item.Id == request.Id.Value, cancellationToken);
                if (target is null)
                {
                    return Result<TargetDeliveryTimeDto>.Fail("Target time was not found.", statusCode: 404);
                }
            }
            else
            {
                target = new TargetDeliveryTime();
                _context.TargetDeliveryTimes.Add(target);
            }

            target.BmuId = request.BmuId;
            target.LaboratoryId = request.LaboratoryId;
            target.TargetMinutes = request.TargetMinutes;
            target.EffectiveFrom = request.EffectiveFrom ?? DateTimeOffset.UtcNow;
            target.EffectiveTo = request.EffectiveTo;
            target.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.TargetDeliveryTimes
                .AsNoTracking()
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .FirstAsync(item => item.Id == target.Id, cancellationToken);

            return Result<TargetDeliveryTimeDto>.Ok(ToTargetDto(saved), "Target time saved successfully.");
        }

        public async Task<Result<IReadOnlyList<AutoAssignmentRuleDto>>> GetAutoAssignmentRulesAsync(CancellationToken cancellationToken = default)
        {
            var rows = await _context.RiderBmuAutoAssignmentRules
                .AsNoTracking()
                .Include(item => item.Rider)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .OrderBy(item => item.Priority)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<AutoAssignmentRuleDto>>.Ok(rows.Select(ToAutoRuleDto).ToList());
        }

        public async Task<Result<AutoAssignmentRuleDto>> SaveAutoAssignmentRuleAsync(
            SaveAutoAssignmentRuleRequest request,
            CancellationToken cancellationToken = default)
        {
            var rider = await _context.Riders.AsNoTracking().FirstOrDefaultAsync(item => item.Id == request.RiderId, cancellationToken);
            if (rider is null)
            {
                return Result<AutoAssignmentRuleDto>.Fail("Rider was not found.", statusCode: 404);
            }

            RiderBmuAutoAssignmentRule? rule;
            if (request.Id.HasValue)
            {
                rule = await _context.RiderBmuAutoAssignmentRules.FirstOrDefaultAsync(item => item.Id == request.Id.Value, cancellationToken);
                if (rule is null)
                {
                    return Result<AutoAssignmentRuleDto>.Fail("Auto assignment rule was not found.", statusCode: 404);
                }
            }
            else
            {
                rule = new RiderBmuAutoAssignmentRule();
                _context.RiderBmuAutoAssignmentRules.Add(rule);
            }

            rule.RiderId = request.RiderId;
            rule.RiderUserId = rider.RiderUserId;
            rule.BmuId = request.BmuId;
            rule.LaboratoryId = request.LaboratoryId;
            rule.Priority = request.Priority;
            rule.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.RiderBmuAutoAssignmentRules
                .AsNoTracking()
                .Include(item => item.Rider)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .FirstAsync(item => item.Id == rule.Id, cancellationToken);

            return Result<AutoAssignmentRuleDto>.Ok(ToAutoRuleDto(saved), "Auto assignment rule saved successfully.");
        }

        private IQueryable<BmuRiderAssignment> AssignmentQuery()
        {
            return _context.BmuRiderAssignments
                .AsNoTracking()
                .Include(assignment => assignment.Rider)
                .Include(assignment => assignment.Bmu)
                .Include(assignment => assignment.Laboratory)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleTicket)
                        .ThenInclude(ticket => ticket.Patient);
        }

        private static BmuRiderAssignmentDto ToDto(BmuRiderAssignment assignment)
        {
            return new BmuRiderAssignmentDto
            {
                Id = assignment.Id,
                AssignmentNumber = assignment.AssignmentNumber,
                RiderName = assignment.Rider.FullName,
                BmuName = assignment.Bmu.Name,
                LaboratoryName = assignment.Laboratory.Name,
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
                    .OrderBy(item => item.SampleBarcode.CNNumber)
                    .Select(item => new BmuRiderAssignmentItemDto
                    {
                        Id = item.Id,
                        SampleBarcodeId = item.SampleBarcodeId,
                        BarcodeValue = item.SampleBarcode.BarcodeValue,
                        CNNumber = item.SampleBarcode.CNNumber,
                        PatientName = item.SampleTicket.Patient.FullName,
                        Status = item.Status,
                        PickupScannedAt = item.PickupScannedAt
                    })
                    .ToList()
            };
        }

        private static TargetDeliveryTimeDto ToTargetDto(TargetDeliveryTime item)
        {
            return new TargetDeliveryTimeDto
            {
                Id = item.Id,
                BmuId = item.BmuId,
                BmuName = item.Bmu.Name,
                LaboratoryId = item.LaboratoryId,
                LaboratoryName = item.Laboratory.Name,
                TargetMinutes = item.TargetMinutes,
                EffectiveFrom = item.EffectiveFrom,
                EffectiveTo = item.EffectiveTo,
                IsActive = item.IsActive
            };
        }

        private static AutoAssignmentRuleDto ToAutoRuleDto(RiderBmuAutoAssignmentRule item)
        {
            return new AutoAssignmentRuleDto
            {
                Id = item.Id,
                RiderId = item.RiderId,
                RiderName = item.Rider.FullName,
                BmuId = item.BmuId,
                BmuName = item.Bmu.Name,
                LaboratoryId = item.LaboratoryId,
                LaboratoryName = item.Laboratory.Name,
                Priority = item.Priority,
                IsActive = item.IsActive
            };
        }

        private static string GenerateReference(string prefix)
        {
            return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..(prefix.Length + 1 + 17 + 1 + 8)];
        }
    }
}
