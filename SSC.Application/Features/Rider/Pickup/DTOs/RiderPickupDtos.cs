using SSC.Domain.Enums;

namespace SSC.Application.Features.Rider.Pickup.DTOs
{
    public sealed class RiderBarcodeScanRequest
    {
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public ScanSource ScanSource { get; init; } = ScanSource.MobileWebCamera;
        public string? DeviceIdentifier { get; init; }
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
        // PM emergency override (per BRD §11/§12 + GeoFencing:AllowProjectManagerOverride config flag).
        public bool ProjectManagerOverrideRequested { get; init; }
        public string? OverrideReason { get; init; }
    }

    public sealed class RiderWorkflowActionRequest
    {
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
        public string? Remarks { get; init; }
        // PM emergency override (per BRD §11/§12 + GeoFencing:AllowProjectManagerOverride config flag).
        public bool ProjectManagerOverrideRequested { get; init; }
        public string? OverrideReason { get; init; }
    }
}
