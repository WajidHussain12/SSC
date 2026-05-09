using System.ComponentModel.DataAnnotations;

namespace SSC.Web.Models.Laboratory
{
    public sealed class LabReportWorklistItemViewModel
    {
        public Guid SampleTicketId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public Guid? LabReportId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public int LabCondition { get; init; }
        public DateTimeOffset? LabReceivedAt { get; init; }
        public int ReportStatus { get; init; }
        public bool HasUpload { get; init; }
        public bool IsFinalized { get; init; }
    }

    public sealed class LabReportUploadViewModel
    {
        public Guid Id { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string OriginalFileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long FileSize { get; init; }
        public DateTimeOffset UploadedAt { get; init; }
        public bool IsFinal { get; init; }
        public int UploadSource { get; init; }
    }

    public sealed class LabReportDetailsViewModel
    {
        public Guid LabReportId { get; init; }
        public string ReportNumber { get; init; } = string.Empty;
        public Guid SampleTicketId { get; init; }
        public Guid? SampleBarcodeId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TicketNumber { get; init; } = string.Empty;
        public string? BarcodeValue { get; init; }
        public string? CNNumber { get; init; }
        public string LaboratoryName { get; init; } = string.Empty;
        public int Status { get; init; }
        public bool IsFinalized { get; init; }
        public DateTimeOffset? MarkedReadyAt { get; init; }
        public DateTimeOffset? FinalizedAt { get; init; }
        public IReadOnlyList<LabReportUploadViewModel> Uploads { get; init; } = Array.Empty<LabReportUploadViewModel>();
        public LabReportUploadViewModel? FinalUpload { get; init; }
        public int? LastSmsStatus { get; init; }
        public int? LastWhatsAppStatus { get; init; }
    }

    public sealed class MarkLabReportReadyViewModel
    {
        public Guid SampleTicketId { get; set; }
        public Guid? SampleBarcodeId { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }

    public sealed class LabReportUploadPageViewModel
    {
        public LabReportDetailsViewModel Details { get; init; } = new();
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public sealed class FinalizeLabReportViewModel
    {
        public Guid LabReportUploadId { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Confirmation is required before finalization.")]
        public bool Confirmed { get; set; }
    }
}
