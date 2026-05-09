using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class WhatsAppNotificationLog : AppendOnlyEntity
    {
        public Guid? PatientId { get; set; }

        public Patient? Patient { get; set; }

        public Guid? SampleTicketId { get; set; }

        public SampleTicket? SampleTicket { get; set; }

        public Guid? LabReportId { get; set; }

        public LabReport? LabReport { get; set; }

        public string Recipient { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? AttachmentPath { get; set; }

        public NotificationType Type { get; set; }

        public NotificationChannel Channel { get; set; } = NotificationChannel.WhatsAppText;

        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

        public string? ProviderResponse { get; set; }

        public string? ErrorMessage { get; set; }

        public int RetryCount { get; set; }

        public DateTimeOffset? SentAt { get; set; }
    }
}
