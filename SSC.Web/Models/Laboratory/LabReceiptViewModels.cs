using System.ComponentModel.DataAnnotations;

namespace SSC.Web.Models.Laboratory
{
    public sealed class LabReceiptSummaryViewModel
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
        public int AssignmentStatus { get; init; }
        public int ReceivingStatus { get; init; }
        public DateTimeOffset? ArrivalTime { get; init; }
        public DateTimeOffset? LabConfirmedAt { get; init; }
    }

    public sealed class LabReceiptItemViewModel
    {
        public Guid AssignmentItemId { get; init; }
        public Guid? ReceivingItemId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public int AssignmentItemStatus { get; init; }
        public int? Condition { get; init; }
        public DateTimeOffset? LabReceivedAt { get; init; }
        public string? Remarks { get; init; }
        public bool IsResolved { get; init; }
    }

    public sealed class LabReceiptDetailsViewModel
    {
        public LabReceiptSummaryViewModel Summary { get; init; } = new();
        public IReadOnlyList<LabReceiptItemViewModel> Items { get; init; } = Array.Empty<LabReceiptItemViewModel>();
    }

    public sealed class ScanLabReceiptViewModel
    {
        [MaxLength(128)]
        public string? BarcodeValue { get; set; }

        [MaxLength(128)]
        public string? CNNumber { get; set; }

        public int ScanSource { get; set; } = 1;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public string Platform { get; set; } = "Web";
        public DateTimeOffset? CapturedAt { get; set; }
        public string? ClientActionId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? AccuracyMeters { get; set; }
    }

    public sealed class MarkLabReceiptConditionViewModel
    {
        public Guid SampleBarcodeId { get; set; }
        public int Condition { get; set; } = 1;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public string Platform { get; set; } = "Web";
        public DateTimeOffset? CapturedAt { get; set; }
        public string? ClientActionId { get; set; }
    }

    public sealed class LabReceiptScanPageViewModel
    {
        public LabReceiptDetailsViewModel Details { get; init; } = new();
        public ScanLabReceiptViewModel ScanForm { get; init; } = new();
        public MarkLabReceiptConditionViewModel ConditionForm { get; init; } = new();
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
