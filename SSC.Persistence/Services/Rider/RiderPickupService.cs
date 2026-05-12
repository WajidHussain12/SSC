using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.Rider.Pickup.DTOs;
using SSC.Application.Interfaces.Geofencing;
using SSC.Application.Interfaces.Rider;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Rider
{
    public sealed class RiderPickupService : IRiderPickupService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGeoFenceValidationService _geoFenceValidationService;

        public RiderPickupService(
            ApplicationDbContext context,
            IGeoFenceValidationService geoFenceValidationService)
        {
            _context = context;
            _geoFenceValidationService = geoFenceValidationService;
        }

        public async Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> GetMyAssignmentsAsync(
            Guid riderUserId,
            CancellationToken cancellationToken = default)
        {
            if (await IsAdminAsync(riderUserId, cancellationToken))
            {
                var adminAssignments = await AssignmentQuery()
                    .OrderByDescending(item => item.AssignedAt)
                    .ToListAsync(cancellationToken);

                return Result<IReadOnlyList<BmuRiderAssignmentDto>>.Ok(adminAssignments.Select(ToDto).ToList());
            }

            var rider = await ResolveRiderAsync(riderUserId, cancellationToken);
            if (!rider.Success || !rider.RiderId.HasValue)
            {
                return Result<IReadOnlyList<BmuRiderAssignmentDto>>.Fail(rider.Message, rider.Errors, rider.StatusCode);
            }

            var assignments = await AssignmentQuery()
                .Where(item => item.RiderId == rider.RiderId.Value)
                .OrderByDescending(item => item.AssignedAt)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<BmuRiderAssignmentDto>>.Ok(assignments.Select(ToDto).ToList());
        }

        public async Task<Result<BmuRiderAssignmentDto>> GetMyAssignmentDetailsAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            if (await IsAdminAsync(riderUserId, cancellationToken))
            {
                var adminAssignment = await AssignmentQuery()
                    .FirstOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);

                return adminAssignment is null
                    ? Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404)
                    : Result<BmuRiderAssignmentDto>.Ok(ToDto(adminAssignment));
            }

            var assignment = await GetOwnedAssignmentAsync(riderUserId, assignmentId, cancellationToken);
            return assignment is null
                ? Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404)
                : Result<BmuRiderAssignmentDto>.Ok(ToDto(assignment));
        }

        public Task<Result<BmuRiderAssignmentDto>> StartPickupAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            return UpdateAssignmentAsync(riderUserId, assignmentId, cancellationToken, assignment =>
            {
                assignment.Status = BmuRiderAssignmentStatus.StartedPickup;
                assignment.StartedAt ??= DateTimeOffset.UtcNow;
            });
        }

        public async Task<Result<BmuRiderAssignmentDto>> ScanPickupBarcodeAsync(
            Guid riderUserId,
            Guid assignmentId,
            RiderBarcodeScanRequest request,
            CancellationToken cancellationToken = default)
        {
            var assignment = await MutableAssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            var barcodeValue = request.BarcodeValue.Trim();
            var cnNumber = request.CNNumber.Trim();
            var item = assignment.Items.FirstOrDefault(row =>
                (!string.IsNullOrWhiteSpace(barcodeValue) && row.SampleBarcode.BarcodeValue == barcodeValue) ||
                (!string.IsNullOrWhiteSpace(cnNumber) && row.SampleBarcode.CNNumber == cnNumber));

            if (item is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Barcode/CN is not part of this assignment.", statusCode: 404);
            }

            if (item.PickupScannedAt.HasValue)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Barcode/CN is already scanned for pickup.", statusCode: 409);
            }

            var alreadyScanned = await _context.SampleBarcodeScanHistories.AnyAsync(
                scan => scan.SampleBarcodeId == item.SampleBarcodeId &&
                        scan.ScanStage == SampleScanStage.RiderPickup,
                cancellationToken);

            if (alreadyScanned)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Barcode/CN pickup scan already exists.", statusCode: 409);
            }

            var geoValidation = await ValidateGeofenceAsync(
                assignment,
                item.SampleTicketId,
                GeoFenceEventType.Pickup,
                GeoFenceEntityType.Bmu,
                assignment.BmuId,
                request.Latitude,
                request.Longitude,
                request.AccuracyMeters,
                request.Platform,
                request.CapturedAt,
                request.ProjectManagerOverrideRequested,
                request.OverrideReason,
                cancellationToken);
            if (!geoValidation.Success)
            {
                return Result<BmuRiderAssignmentDto>.Fail(geoValidation.Message, geoValidation.Errors, geoValidation.StatusCode);
            }

            var now = DateTimeOffset.UtcNow;
            assignment.Status = BmuRiderAssignmentStatus.PickupScanning;
            assignment.Platform = ParsePlatform(request.Platform);
            assignment.PickupLatitude = request.Latitude;
            assignment.PickupLongitude = request.Longitude;
            assignment.PickupAccuracyMeters = request.AccuracyMeters;
            assignment.PickupDistanceMeters = geoValidation.Snapshot?.DistanceMeters;
            assignment.PickupAllowedRadiusMeters = geoValidation.Snapshot?.AllowedRadiusMeters;
            assignment.IsPickupInsideGeofence = geoValidation.Snapshot?.IsInsideGeofence;
            assignment.PickupGeoValidatedAt = now;
            assignment.PickupOverrideUsed = geoValidation.Snapshot?.OverrideUsed ?? false;
            item.PickupScannedAt = now;
            item.Status = SampleStatus.RiderPickupScanned;
            item.SampleBarcode.CurrentSampleStatus = SampleStatus.RiderPickupScanned;
            item.SampleBarcode.BarcodeStatus = BarcodeStatus.PickedUpByRider;
            item.SampleTicket.Status = SampleStatus.RiderPickupScanned;

            _context.SampleBarcodeScanHistories.Add(new SampleBarcodeScanHistory
            {
                SampleBarcodeId = item.SampleBarcodeId,
                SampleTicketId = item.SampleTicketId,
                BarcodeValue = item.SampleBarcode.BarcodeValue,
                CNNumber = item.SampleBarcode.CNNumber,
                ScanStage = SampleScanStage.RiderPickup,
                ScanSource = request.ScanSource,
                ScanResult = ScanResult.Success,
                ScannedByUserId = riderUserId,
                RiderId = assignment.RiderId,
                BmuId = assignment.BmuId,
                ScannedAt = request.CapturedAt ?? now,
                DeviceIdentifier = request.DeviceIdentifier ?? request.ClientActionId,
                Remarks = "Rider pickup scan at BMU."
            });

            _context.SampleStatusHistories.Add(new SampleStatusHistory
            {
                SampleTicketId = item.SampleTicketId,
                OldStatus = SampleStatus.AssignedToRider,
                NewStatus = SampleStatus.RiderPickupScanned,
                ChangedByUserId = riderUserId,
                ChangedAt = now,
                Remarks = "Rider scanned sample at BMU pickup."
            });

            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        public async Task<Result<BmuRiderAssignmentDto>> CompletePickupAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            var assignment = await MutableAssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (assignment.Items.Any(item => !item.PickupScannedAt.HasValue))
            {
                return Result<BmuRiderAssignmentDto>.Fail("Pickup cannot complete until all samples are scanned.", statusCode: 400);
            }

            var now = DateTimeOffset.UtcNow;
            assignment.Status = BmuRiderAssignmentStatus.PickupCompleted;
            assignment.PickupCompletedAt = now;

            foreach (var item in assignment.Items)
            {
                item.Status = SampleStatus.PickupCompleted;
                item.SampleBarcode.CurrentSampleStatus = SampleStatus.PickupCompleted;
                item.SampleTicket.Status = SampleStatus.PickupCompleted;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        public async Task<Result<BmuRiderAssignmentDto>> DepartToLabAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            var assignment = await MutableAssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (assignment.Status != BmuRiderAssignmentStatus.PickupCompleted)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Rider can depart only after pickup is completed.", statusCode: 400);
            }

            var now = DateTimeOffset.UtcNow;
            assignment.Status = BmuRiderAssignmentStatus.DepartedToLab;
            assignment.DepartedToLabAt = now;
            assignment.TargetDeliveryDeadline = assignment.TargetDeliveryMinutes.HasValue
                ? now.AddMinutes(assignment.TargetDeliveryMinutes.Value)
                : null;

            foreach (var item in assignment.Items)
            {
                item.Status = SampleStatus.InTransitToLab;
                item.SampleBarcode.CurrentSampleStatus = SampleStatus.InTransitToLab;
                item.SampleBarcode.BarcodeStatus = BarcodeStatus.InTransitToLab;
                item.SampleTicket.Status = SampleStatus.InTransitToLab;
            }

            if (assignment.RiderJourney is null)
            {
                _context.RiderJourneys.Add(new RiderJourney
                {
                    BmuRiderAssignmentId = assignment.Id,
                    RiderId = assignment.RiderId,
                    RiderUserId = assignment.RiderUserId,
                    Status = JourneyStatus.DepartedToLab,
                    StartedAt = now,
                    TargetMinutes = assignment.TargetDeliveryMinutes,
                    TimingStatus = DeliveryTimingStatus.Pending
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        public async Task<Result<BmuRiderAssignmentDto>> ArrivedAtLabAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default)
        {
            var assignment = await MutableAssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (assignment.Status != BmuRiderAssignmentStatus.DepartedToLab)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Arrival can be marked only after departure to lab.", statusCode: 400);
            }

            var now = DateTimeOffset.UtcNow;
            assignment.Status = BmuRiderAssignmentStatus.ArrivedAtLab;
            assignment.ArrivedAtLabAt = now;
            assignment.TimingStatus = assignment.TargetDeliveryDeadline.HasValue && now > assignment.TargetDeliveryDeadline.Value
                ? DeliveryTimingStatus.Delayed
                : DeliveryTimingStatus.OnTime;

            foreach (var item in assignment.Items)
            {
                item.Status = SampleStatus.DeliveredToLabByRider;
                item.SampleBarcode.CurrentSampleStatus = SampleStatus.DeliveredToLabByRider;
                item.SampleTicket.Status = SampleStatus.DeliveredToLabByRider;
            }

            if (assignment.RiderJourney is not null)
            {
                assignment.RiderJourney.Status = JourneyStatus.ArrivedAtLab;
                assignment.RiderJourney.DeliveredByRiderAt = now;
                assignment.RiderJourney.TimingStatus = assignment.TimingStatus;
                assignment.RiderJourney.DurationMinutes = assignment.DepartedToLabAt.HasValue
                    ? (int)Math.Ceiling((now - assignment.DepartedToLabAt.Value).TotalMinutes)
                    : null;
            }

            _context.RiderDeliveryConfirmations.Add(new RiderDeliveryConfirmation
            {
                BmuRiderAssignmentId = assignment.Id,
                RiderJourneyId = assignment.RiderJourney?.Id,
                RiderId = assignment.RiderId,
                RiderUserId = assignment.RiderUserId,
                DeliveredAt = now,
                Remarks = "Rider marked samples handed over to lab. Lab confirmation is still pending."
            });

            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        public async Task<Result<BmuRiderAssignmentDto>> MarkDeliveredAsync(
            Guid riderUserId,
            Guid assignmentId,
            RiderWorkflowActionRequest request,
            CancellationToken cancellationToken = default)
        {
            var assignment = await MutableAssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            if (assignment.Status is BmuRiderAssignmentStatus.Delivered or BmuRiderAssignmentStatus.ArrivedAtLab)
            {
                return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
            }

            if (assignment.Status is BmuRiderAssignmentStatus.Cancelled or BmuRiderAssignmentStatus.Completed or BmuRiderAssignmentStatus.LabConfirmed)
            {
                return Result<BmuRiderAssignmentDto>.Fail("This assignment is already closed for rider delivery.", statusCode: 400);
            }

            if (assignment.Status is not (BmuRiderAssignmentStatus.PickupCompleted or BmuRiderAssignmentStatus.DepartedToLab or BmuRiderAssignmentStatus.InTransit))
            {
                return Result<BmuRiderAssignmentDto>.Fail("Delivery can be marked only after pickup is completed.", statusCode: 400);
            }

            var firstTicketId = assignment.Items
                .OrderBy(item => item.CreatedAt)
                .Select(item => item.SampleTicketId)
                .FirstOrDefault();
            var geoValidation = await ValidateGeofenceAsync(
                assignment,
                firstTicketId == Guid.Empty ? null : firstTicketId,
                GeoFenceEventType.Delivery,
                GeoFenceEntityType.Lab,
                assignment.LaboratoryId,
                request.Latitude,
                request.Longitude,
                request.AccuracyMeters,
                request.Platform,
                request.CapturedAt,
                request.ProjectManagerOverrideRequested,
                request.OverrideReason,
                cancellationToken);
            if (!geoValidation.Success)
            {
                return Result<BmuRiderAssignmentDto>.Fail(geoValidation.Message, geoValidation.Errors, geoValidation.StatusCode);
            }

            var now = request.CapturedAt ?? DateTimeOffset.UtcNow;
            if (!assignment.DepartedToLabAt.HasValue)
            {
                assignment.DepartedToLabAt = now;
                assignment.TargetDeliveryDeadline = assignment.TargetDeliveryMinutes.HasValue
                    ? now.AddMinutes(assignment.TargetDeliveryMinutes.Value)
                    : null;
            }

            assignment.Status = BmuRiderAssignmentStatus.Delivered;
            assignment.ArrivedAtLabAt = now;
            assignment.Platform = ParsePlatform(request.Platform);
            assignment.DeliveryLatitude = request.Latitude;
            assignment.DeliveryLongitude = request.Longitude;
            assignment.DeliveryAccuracyMeters = request.AccuracyMeters;
            assignment.DeliveryDistanceMeters = geoValidation.Snapshot?.DistanceMeters;
            assignment.DeliveryAllowedRadiusMeters = geoValidation.Snapshot?.AllowedRadiusMeters;
            assignment.IsDeliveryInsideGeofence = geoValidation.Snapshot?.IsInsideGeofence;
            assignment.DeliveryGeoValidatedAt = now;
            assignment.DeliveryOverrideUsed = geoValidation.Snapshot?.OverrideUsed ?? false;
            assignment.TimingStatus = assignment.TargetDeliveryDeadline.HasValue && now > assignment.TargetDeliveryDeadline.Value
                ? DeliveryTimingStatus.Delayed
                : DeliveryTimingStatus.OnTime;

            foreach (var item in assignment.Items)
            {
                item.Status = SampleStatus.Delivered;
                item.SampleBarcode.CurrentSampleStatus = SampleStatus.Delivered;
                item.SampleBarcode.BarcodeStatus = BarcodeStatus.Delivered;
                item.SampleTicket.Status = SampleStatus.Delivered;

                _context.SampleStatusHistories.Add(new SampleStatusHistory
                {
                    SampleTicketId = item.SampleTicketId,
                    OldStatus = SampleStatus.InTransitToLab,
                    NewStatus = SampleStatus.Delivered,
                    ChangedByUserId = riderUserId,
                    ChangedAt = now,
                    Remarks = request.Remarks ?? "Rider marked sample delivered to lab."
                });
            }

            if (assignment.RiderJourney is not null)
            {
                assignment.RiderJourney.Status = JourneyStatus.ArrivedAtLab;
                assignment.RiderJourney.DeliveredByRiderAt = now;
                assignment.RiderJourney.TimingStatus = assignment.TimingStatus;
                assignment.RiderJourney.DurationMinutes = assignment.DepartedToLabAt.HasValue
                    ? (int)Math.Ceiling((now - assignment.DepartedToLabAt.Value).TotalMinutes)
                    : null;
            }

            _context.RiderDeliveryConfirmations.Add(new RiderDeliveryConfirmation
            {
                BmuRiderAssignmentId = assignment.Id,
                RiderJourneyId = assignment.RiderJourney?.Id,
                RiderId = assignment.RiderId,
                RiderUserId = assignment.RiderUserId,
                DeliveredAt = now,
                Remarks = string.IsNullOrWhiteSpace(request.Remarks)
                    ? "Rider marked samples delivered to lab. Lab POD confirmation is pending."
                    : request.Remarks.Trim()
            });

            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        private async Task<Result<BmuRiderAssignmentDto>> UpdateAssignmentAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken,
            Action<BmuRiderAssignment> update)
        {
            var assignment = await _context.BmuRiderAssignments
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);

            if (assignment is null)
            {
                return Result<BmuRiderAssignmentDto>.Fail("Assignment was not found.", statusCode: 404);
            }

            update(assignment);
            await _context.SaveChangesAsync(cancellationToken);
            return await GetMyAssignmentDetailsAsync(riderUserId, assignmentId, cancellationToken);
        }

        private async Task<RiderResolveResult> ResolveRiderAsync(Guid riderUserId, CancellationToken cancellationToken)
        {
            var rider = await _context.Riders
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.RiderUserId == riderUserId && item.IsActive && !item.IsDeleted, cancellationToken);

            return rider is null
                ? RiderResolveResult.Fail("Active rider profile was not found.", 403)
                : RiderResolveResult.Ok(rider.Id);
        }

        private async Task<bool> IsAdminAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.UserProfiles
                .AsNoTracking()
                .AnyAsync(
                    profile => profile.UserId == userId &&
                               profile.UserType == UserType.Admin &&
                               profile.IsActive &&
                               !profile.IsDeleted,
                    cancellationToken);
        }

        private async Task<BmuRiderAssignment?> GetOwnedAssignmentAsync(
            Guid riderUserId,
            Guid assignmentId,
            CancellationToken cancellationToken)
        {
            return await AssignmentQuery()
                .FirstOrDefaultAsync(item => item.Id == assignmentId && item.RiderUserId == riderUserId, cancellationToken);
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

        private IQueryable<BmuRiderAssignment> MutableAssignmentQuery()
        {
            return _context.BmuRiderAssignments
                .Include(assignment => assignment.RiderJourney)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleTicket);
        }

        private async Task<GeoValidationOutcome> ValidateGeofenceAsync(
            BmuRiderAssignment assignment,
            Guid? sampleTicketId,
            GeoFenceEventType eventType,
            GeoFenceEntityType targetEntityType,
            Guid targetEntityId,
            decimal? latitude,
            decimal? longitude,
            decimal? accuracyMeters,
            string platform,
            DateTimeOffset? capturedAt,
            bool projectManagerOverrideRequested,
            string? overrideReason,
            CancellationToken cancellationToken)
        {
            var validation = await _geoFenceValidationService.ValidateAndLogAsync(
                new GeoValidationRequestDto
                {
                    AssignmentId = assignment.Id,
                    SampleTicketId = sampleTicketId,
                    RiderId = assignment.RiderId,
                    EventType = eventType,
                    TargetEntityType = targetEntityType,
                    TargetEntityId = targetEntityId,
                    Latitude = latitude,
                    Longitude = longitude,
                    AccuracyMeters = accuracyMeters,
                    Platform = platform,
                    CapturedAt = capturedAt,
                    ProjectManagerOverrideRequested = projectManagerOverrideRequested,
                    OverrideReason = overrideReason
                },
                cancellationToken);

            return validation.CanProceed
                ? GeoValidationOutcome.Ok(validation)
                : GeoValidationOutcome.Fail(validation.Message);
        }

        private static WorkflowPlatform ParsePlatform(string? platform)
        {
            return Enum.TryParse<WorkflowPlatform>(platform, ignoreCase: true, out var parsed)
                ? parsed
                : WorkflowPlatform.Web;
        }

        private sealed class GeoValidationOutcome : Result
        {
            public GeoValidationResultDto? Snapshot { get; init; }

            public static GeoValidationOutcome Ok(GeoValidationResultDto snapshot)
            {
                return new GeoValidationOutcome
                {
                    Success = true,
                    StatusCode = 200,
                    Message = snapshot.Message,
                    Snapshot = snapshot
                };
            }

            public static GeoValidationOutcome Fail(string message)
            {
                return new GeoValidationOutcome
                {
                    Success = false,
                    StatusCode = 400,
                    Message = message
                };
            }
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

        private sealed class RiderResolveResult : Result
        {
            public Guid? RiderId { get; init; }

            public static RiderResolveResult Ok(Guid riderId)
            {
                return new RiderResolveResult
                {
                    Success = true,
                    StatusCode = 200,
                    RiderId = riderId
                };
            }

            public static RiderResolveResult Fail(string message, int statusCode)
            {
                return new RiderResolveResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
