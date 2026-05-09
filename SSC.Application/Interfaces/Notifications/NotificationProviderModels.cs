namespace SSC.Application.Interfaces.Notifications
{
    public sealed class SmsNotificationRequest
    {
        public Guid NotificationLogId { get; init; }
        public string Recipient { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string? ReferenceId { get; init; }
    }

    public sealed class WhatsAppNotificationRequest
    {
        public Guid NotificationLogId { get; init; }
        public string Recipient { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string? AttachmentPath { get; init; }
        public string? ReportLink { get; init; }
        public string? ReferenceId { get; init; }
    }

    public sealed class NotificationProviderResult
    {
        public bool Success { get; init; }
        public bool Skipped { get; init; }
        public string? ProviderMessageId { get; init; }
        public string? ProviderStatus { get; init; }
        public string? ErrorCode { get; init; }
        public string SafeMessage { get; init; } = string.Empty;
        public DateTimeOffset? SentAt { get; init; }

        public static NotificationProviderResult Sent(
            string safeMessage,
            string? providerMessageId = null,
            string? providerStatus = null)
        {
            return new NotificationProviderResult
            {
                Success = true,
                ProviderMessageId = providerMessageId,
                ProviderStatus = providerStatus,
                SafeMessage = safeMessage,
                SentAt = DateTimeOffset.UtcNow
            };
        }

        public static NotificationProviderResult Skip(string safeMessage)
        {
            return new NotificationProviderResult
            {
                Skipped = true,
                SafeMessage = safeMessage
            };
        }

        public static NotificationProviderResult Fail(string safeMessage, string? errorCode = null)
        {
            return new NotificationProviderResult
            {
                ErrorCode = errorCode,
                SafeMessage = safeMessage
            };
        }
    }
}
