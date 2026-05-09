namespace SSC.Application.Features.Notifications.DTOs
{
    public sealed class NotificationLogDto
    {
        public Guid Id { get; init; }
        public Guid? LabReportId { get; init; }
        public string Channel { get; init; } = string.Empty;
        public string Type { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string RecipientMasked { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public int RetryCount { get; init; }
        public DateTimeOffset? SentAt { get; init; }
        public string ProviderResponse { get; init; } = string.Empty;
        public string ErrorMessage { get; init; } = string.Empty;
    }

    public sealed class NotificationRetryResultDto
    {
        public NotificationLogDto Log { get; init; } = new();
        public string ResultMessage { get; init; } = string.Empty;
    }
}
