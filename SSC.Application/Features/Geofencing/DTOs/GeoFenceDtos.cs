using SSC.Domain.Enums;

namespace SSC.Application.Features.Geofencing.DTOs
{
    public sealed class GeoFenceLocationDto
    {
        public Guid Id { get; init; }
        public GeoFenceEntityType EntityType { get; init; }
        public Guid EntityId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Latitude { get; init; }
        public decimal Longitude { get; init; }
        public decimal RadiusMeters { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveGeoFenceLocationRequest
    {
        public GeoFenceEntityType EntityType { get; init; }
        public Guid EntityId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Latitude { get; init; }
        public decimal Longitude { get; init; }
        public decimal RadiusMeters { get; init; }
        public bool IsActive { get; init; } = true;
        public string? Remarks { get; init; }
    }

    public sealed class GeoFenceFilterDto
    {
        public GeoFenceEntityType? EntityType { get; init; }
        public Guid? EntityId { get; init; }
        public bool? IsActive { get; init; }
    }

    public sealed class GeoValidationRequestDto
    {
        public Guid? AssignmentId { get; init; }
        public Guid? SampleTicketId { get; init; }
        public Guid? RiderId { get; init; }
        public GeoFenceEventType EventType { get; init; }
        public GeoFenceEntityType TargetEntityType { get; init; }
        public Guid TargetEntityId { get; init; }
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        // When true and config GeoFencing:AllowProjectManagerOverride = true,
        // the validation will proceed even if the rider is outside the fence.
        // The override and its reason are still recorded in TaskGeoFenceLog.
        public bool ProjectManagerOverrideRequested { get; init; }
        public string? OverrideReason { get; init; }
    }

    public sealed class GeoValidationResultDto
    {
        public bool GeoValidationApplied { get; init; }
        public bool CanProceed { get; init; } = true;
        public bool? IsInsideGeofence { get; init; }
        public decimal? DistanceMeters { get; init; }
        public decimal? AllowedRadiusMeters { get; init; }
        public decimal? AccuracyMeters { get; init; }
        public decimal? TargetLatitude { get; init; }
        public decimal? TargetLongitude { get; init; }
        public bool OverrideUsed { get; init; }
        public string Message { get; init; } = string.Empty;
    }

    public sealed class RouteDistanceResultDto
    {
        public decimal? StraightLineDistanceMeters { get; init; }
        public decimal? RouteDistanceMeters { get; init; }
        public int? DurationSeconds { get; init; }
        public string Provider { get; init; } = "None";
        public string Status { get; init; } = "Skipped";
        public string Message { get; init; } = string.Empty;
    }
}
