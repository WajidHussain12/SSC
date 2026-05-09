using SSC.Domain.Enums;

namespace SSC.Application.Features.Laboratory.Reports.DTOs
{
    public sealed class LabReportWorklistItemDto
    {
        public Guid SampleTicketId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public Guid? LabReportId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public LabSampleCondition LabCondition { get; init; }
        public DateTimeOffset? LabReceivedAt { get; init; }
        public LabReportStatus ReportStatus { get; init; } = LabReportStatus.Pending;
        public bool HasUpload { get; init; }
        public bool IsFinalized { get; init; }
    }

    public sealed class LabReportUploadDto
    {
        public Guid Id { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string OriginalFileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long FileSize { get; init; }
        public DateTimeOffset UploadedAt { get; init; }
        public bool IsFinal { get; init; }
        public UploadSource UploadSource { get; init; }
    }

    public sealed class LabReportNotificationSummaryDto
    {
        public NotificationStatus SmsStatus { get; init; }
        public NotificationStatus WhatsAppStatus { get; init; }
        public string SmsMessage { get; init; } = string.Empty;
        public string WhatsAppMessage { get; init; } = string.Empty;
    }

    public sealed class LabReportDetailsDto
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
        public LabReportStatus Status { get; init; }
        public bool IsFinalized { get; init; }
        public DateTimeOffset? MarkedReadyAt { get; init; }
        public DateTimeOffset? FinalizedAt { get; init; }
        public IReadOnlyList<LabReportUploadDto> Uploads { get; init; } = Array.Empty<LabReportUploadDto>();
        public LabReportUploadDto? FinalUpload { get; init; }
        public NotificationStatus? LastSmsStatus { get; init; }
        public NotificationStatus? LastWhatsAppStatus { get; init; }
    }

    public sealed class MarkLabReportReadyRequest
    {
        public Guid SampleTicketId { get; init; }
        public Guid? SampleBarcodeId { get; init; }
        public string? Remarks { get; init; }
    }

    public sealed class UploadLabReportFileRequest
    {
        public Guid LabReportId { get; init; }
        public Stream Content { get; init; } = Stream.Null;
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long FileSize { get; init; }
        public UploadSource UploadSource { get; init; } = UploadSource.DeviceFile;
        public string? Remarks { get; init; }
    }

    public sealed class FinalizeLabReportRequest
    {
        public Guid LabReportId { get; init; }
        public Guid LabReportUploadId { get; init; }
        public bool Confirmed { get; init; }
    }

    public sealed class NotifyLabReportResultRequest
    {
        public Guid LabReportId { get; init; }
        public bool SendSms { get; init; } = true;
        public bool SendWhatsApp { get; init; } = true;
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? Remarks { get; init; }
    }

    public sealed class CompleteLabReportTaskRequest
    {
        public Guid LabReportId { get; init; }
        public string Platform { get; init; } = "Web";
        public DateTimeOffset? CapturedAt { get; init; }
        public string? ClientActionId { get; init; }
        public string? Remarks { get; init; }
    }

    public sealed class LabReportFileDto
    {
        public byte[] Content { get; init; } = Array.Empty<byte>();
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = "application/octet-stream";
    }

    public sealed class StoredReportFileDto
    {
        public string FileName { get; init; } = string.Empty;
        public string OriginalFileName { get; init; } = string.Empty;
        public string RelativePath { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long FileSize { get; init; }
        public bool ConversionPending { get; init; }
    }
}
