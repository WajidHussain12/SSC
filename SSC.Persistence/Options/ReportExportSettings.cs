namespace SSC.Persistence.Options
{
    public sealed class ReportExportSettings
    {
        public const string SectionName = "ReportExportSettings";

        public int MaxRows { get; init; } = 5000;

        public int DefaultDateRangeDays { get; init; } = 31;
    }
}
