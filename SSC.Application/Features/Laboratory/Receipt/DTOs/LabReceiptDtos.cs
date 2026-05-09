using SSC.Domain.Enums;

namespace SSC.Application.Features.Laboratory.Receipt.DTOs
{
    public sealed class LabReceiptSummaryDto
    {
        public Guid AssignmentId { get; init; }
        public Guid? ReceivingId { get; init; }
        public string AssignmentNumber { get; init; } = string.Empty;
        public string? ReceivingNumber { get; init; }
        public string RiderName { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public int TotalSamples { get; init; }
        public int ReceivedCount { get; init; }
        public int PendingCount { get; init; }
        public int IssueCount { get; init; }
        public BmuRiderAssignmentStatus AssignmentStatus { get; init; }
        public LabReceivingStatus ReceivingStatus { get; init; }
        public DateTimeOffset? ArrivalTime { get; init; }
        public DateTimeOffset? LabConfirmedAt { get; init; }
    }

    public sealed class LabReceiptItemDto
    {
        public Guid AssignmentItemId { get; init; }
        public Guid? ReceivingItemId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public SampleStatus AssignmentItemStatus { get; init; }
        public LabSampleCondition? Condition { get; init; }
        public DateTimeOffset? LabReceivedAt { get; init; }
        public string? Remarks { get; init; }
        public bool IsResolved { get; init; }
    }

    public sealed class LabReceiptDetailsDto
    {
        public LabReceiptSummaryDto Summary { get; init; } = new();
        public IReadOnlyList<LabReceiptItemDto> Items { get; init; } = Array.Empty<LabReceiptItemDto>();
    }

    public sealed record ScanLabSampleReceiptRequest
    {
        public string? BarcodeValue { get; init; }
        public string? CNNumber { get; init; }
        public ScanSource ScanSource { get; init; } = ScanSource.DesktopScanner;
        public string? DeviceIdentifier { get; init; }
        public string? Remarks { get; init; }
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
    }

    public sealed record MarkLabReceiptItemConditionRequest
    {
        public Guid SampleBarcodeId { get; init; }
        public LabSampleCondition Condition { get; init; }
        public string? Remarks { get; init; }
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? DeviceId { get; init; }
    }

    public sealed record ManualLabReceiptConfirmationRequest
    {
        public Guid SampleBarcodeId { get; init; }
        public LabSampleCondition Condition { get; init; } = LabSampleCondition.Received;
        public string Remarks { get; init; } = string.Empty;
    }

    public sealed record CompleteLabReceiptRequest
    {
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? Remarks { get; init; }
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
    }
}
