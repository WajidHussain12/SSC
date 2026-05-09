namespace SSC.Persistence.Options
{
    public sealed class WorkflowAutomationOptions
    {
        public const string SectionName = "WorkflowAutomation";

        public bool EnableAutoInTransit { get; set; } = true;
        public int AutoInTransitAfterMinutes { get; set; } = 15;
        public int AutoInTransitScanIntervalMinutes { get; set; } = 1;
        public int BatchSize { get; set; } = 100;
    }
}
