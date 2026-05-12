using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Interfaces.Geofencing;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.Options;

namespace SSC.Persistence.Services.Geofencing
{
    public sealed class GeoFenceValidationService : IGeoFenceValidationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGeoDistanceService _distanceService;
        private readonly GeoFencingOptions _options;

        public GeoFenceValidationService(
            ApplicationDbContext context,
            IGeoDistanceService distanceService,
            IOptions<GeoFencingOptions> options)
        {
            _context = context;
            _distanceService = distanceService;
            _options = options.Value;
        }

        public async Task<GeoValidationResultDto> ValidateAndLogAsync(
            GeoValidationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var capturedAt = request.CapturedAt ?? DateTimeOffset.UtcNow;
            var platform = ParsePlatform(request.Platform);

            if (!_options.Enabled)
            {
                await AddLogAsync(request, platform, capturedAt, null, null, null, null, "Geofencing disabled.", cancellationToken);
                return new GeoValidationResultDto
                {
                    GeoValidationApplied = false,
                    CanProceed = true,
                    Message = "Geofencing is disabled."
                };
            }

            if (!request.Latitude.HasValue || !request.Longitude.HasValue)
            {
                var canProceedWithoutLocation = !_options.EnableStrictValidation;
                await AddLogAsync(request, platform, capturedAt, null, null, null, null, "Location was not provided.", cancellationToken);
                return new GeoValidationResultDto
                {
                    GeoValidationApplied = true,
                    CanProceed = canProceedWithoutLocation,
                    Message = canProceedWithoutLocation ? "Location missing; allowed because strict validation is disabled." : "Location is required for this action."
                };
            }

            var geofence = await _context.GeoFenceLocations
                .AsNoTracking()
                .Where(item => item.EntityType == request.TargetEntityType &&
                               item.EntityId == request.TargetEntityId &&
                               item.IsActive &&
                               !item.IsDeleted)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (geofence is null)
            {
                var canProceedWithoutConfiguredFence = !_options.EnableStrictValidation;
                await AddLogAsync(request, platform, capturedAt, null, null, null, null, "Target geofence is not configured.", cancellationToken);
                return new GeoValidationResultDto
                {
                    GeoValidationApplied = true,
                    CanProceed = canProceedWithoutConfiguredFence,
                    Message = canProceedWithoutConfiguredFence ? "Geofence missing; allowed because strict validation is disabled." : "Target geofence is not configured."
                };
            }

            var radius = geofence.RadiusMeters > 0 ? geofence.RadiusMeters : Math.Max(1, _options.DefaultRadiusMeters);
            var distance = _distanceService.CalculateDistanceMeters(
                request.Latitude.Value,
                request.Longitude.Value,
                geofence.Latitude,
                geofence.Longitude);
            var inside = distance <= radius;
            var accuracyAllowed = !request.AccuracyMeters.HasValue ||
                                  _options.MaxAllowedAccuracyMeters <= 0 ||
                                  request.AccuracyMeters.Value <= _options.MaxAllowedAccuracyMeters;

            var baseAllowed = inside && accuracyAllowed;
            var overrideAllowed = !baseAllowed
                                  && request.ProjectManagerOverrideRequested
                                  && _options.AllowProjectManagerOverride;
            var canProceed = baseAllowed || overrideAllowed || !_options.EnableStrictValidation;
            var overrideUsed = overrideAllowed && !baseAllowed;

            var message = inside
                ? "Location is inside configured geofence."
                : "Location is outside configured geofence.";
            if (!accuracyAllowed)
            {
                message += " Location accuracy is outside the configured limit.";
            }
            if (overrideUsed)
            {
                var reason = string.IsNullOrWhiteSpace(request.OverrideReason)
                    ? "no reason provided"
                    : request.OverrideReason!.Trim();
                message += $" Project Manager override accepted (reason: {reason}).";
            }

            await AddLogAsync(
                request,
                platform,
                capturedAt,
                geofence,
                distance,
                radius,
                inside,
                message,
                cancellationToken);

            return new GeoValidationResultDto
            {
                GeoValidationApplied = true,
                CanProceed = canProceed,
                IsInsideGeofence = inside,
                DistanceMeters = distance,
                AllowedRadiusMeters = radius,
                AccuracyMeters = request.AccuracyMeters,
                TargetLatitude = geofence.Latitude,
                TargetLongitude = geofence.Longitude,
                OverrideUsed = overrideUsed,
                Message = message
            };
        }

        private async Task AddLogAsync(
            GeoValidationRequestDto request,
            WorkflowPlatform platform,
            DateTimeOffset capturedAt,
            GeoFenceLocation? geofence,
            decimal? distanceMeters,
            decimal? allowedRadiusMeters,
            bool? isInside,
            string message,
            CancellationToken cancellationToken)
        {
            _context.TaskGeoFenceLogs.Add(new TaskGeoFenceLog
            {
                BmuRiderAssignmentId = request.AssignmentId,
                SampleTicketId = request.SampleTicketId,
                RiderId = request.RiderId,
                EventType = request.EventType,
                TargetEntityType = request.TargetEntityType,
                TargetEntityId = request.TargetEntityId,
                RiderLatitude = request.Latitude,
                RiderLongitude = request.Longitude,
                TargetLatitude = geofence?.Latitude,
                TargetLongitude = geofence?.Longitude,
                DistanceMeters = distanceMeters,
                AllowedRadiusMeters = allowedRadiusMeters,
                IsInsideGeofence = isInside,
                AccuracyMeters = request.AccuracyMeters,
                Platform = platform,
                CapturedAt = capturedAt,
                ServerReceivedAt = DateTimeOffset.UtcNow,
                ValidationMessage = message
            });

            await _context.SaveChangesAsync(cancellationToken);
        }

        private static WorkflowPlatform ParsePlatform(string? platform)
        {
            return Enum.TryParse<WorkflowPlatform>(platform, ignoreCase: true, out var parsed)
                ? parsed
                : WorkflowPlatform.Web;
        }
    }
}
