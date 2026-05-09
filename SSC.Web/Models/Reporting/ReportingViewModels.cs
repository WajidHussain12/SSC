namespace SSC.Web.Models.Reporting
{
    public sealed class DashboardMetricViewModel
    {
        public string Label { get; init; } = string.Empty;
        public string Value { get; init; } = "0";
        public string IconCssClass { get; init; } = "fa-solid fa-chart-simple";
        public string Tone { get; init; } = "blue";
    }

    public sealed class DashboardStatusCountViewModel
    {
        public string Status { get; init; } = string.Empty;
        public int Count { get; init; }
    }

    public sealed class DashboardRecentItemViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Subtitle { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }
        public string Route { get; init; } = string.Empty;
    }

    public sealed class DashboardViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Subtitle { get; init; } = string.Empty;
        public IReadOnlyList<DashboardMetricViewModel> Metrics { get; init; } = Array.Empty<DashboardMetricViewModel>();
        public IReadOnlyList<DashboardStatusCountViewModel> StatusCounts { get; init; } = Array.Empty<DashboardStatusCountViewModel>();
        public IReadOnlyList<DashboardRecentItemViewModel> RecentItems { get; init; } = Array.Empty<DashboardRecentItemViewModel>();
        public string EmptyStateMessage { get; init; } = "No records found yet.";
    }

    public sealed class ReportRowViewModel
    {
        public Guid Id { get; init; }
        public string PrimaryText { get; init; } = string.Empty;
        public string SecondaryText { get; init; } = string.Empty;
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobile { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public string RiderName { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }
    }

    public sealed class PagedReportViewModel
    {
        public IReadOnlyList<ReportRowViewModel> Items { get; init; } = Array.Empty<ReportRowViewModel>();
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
    }

    public sealed class ReportPageViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Endpoint { get; init; } = string.Empty;
        public string Search { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? DateFrom { get; init; }
        public DateTimeOffset? DateTo { get; init; }
        public PagedReportViewModel Results { get; init; } = new();
    }

    public sealed class TrackingTimelineItemViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }
        public string IconCssClass { get; init; } = "fa-solid fa-circle";
    }

    public sealed class SampleTrackingViewModel
    {
        public Guid SampleTicketId { get; init; }
        public Guid? SampleBarcodeId { get; init; }
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobile { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public string CurrentStatus { get; init; } = string.Empty;
        public IReadOnlyList<TrackingTimelineItemViewModel> Timeline { get; init; } = Array.Empty<TrackingTimelineItemViewModel>();
    }

    public sealed class TrackingPageViewModel
    {
        public string Title { get; init; } = "Sample Tracking";
        public string? TicketNumber { get; init; }
        public string? BarcodeValue { get; init; }
        public string? CNNumber { get; init; }
        public SampleTrackingViewModel? Result { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
