namespace SSC.Persistence.Options
{
    public sealed class NotificationSettings
    {
        public const string SectionName = "NotificationSettings";

        public bool SmsEnabled { get; set; }
        public bool WhatsAppEnabled { get; set; }
        public string? ProviderName { get; set; }
        public bool TestMode { get; set; } = true;
        public string? SmsApiUrl { get; set; }
        public string? SmsApiKey { get; set; }
        public string? SmsSenderId { get; set; }
        public int SmsTimeoutSeconds { get; set; } = 30;
        public string? WhatsAppApiUrl { get; set; }
        public string? WhatsAppApiKey { get; set; }
        public string? WhatsAppSenderId { get; set; }
        public int WhatsAppTimeoutSeconds { get; set; } = 30;
        public string? WhatsAppTemplateName { get; set; }
        public string? ReportDownloadBaseUrl { get; set; }
        public int RetryCount { get; set; } = 2;
        public int RetryDelaySeconds { get; set; } = 3;
    }
}
