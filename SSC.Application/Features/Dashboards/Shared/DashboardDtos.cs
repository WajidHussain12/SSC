namespace SSC.Application.Features.Dashboards.Shared
{
    public sealed class DashboardMetricDto
    {
        public string Label { get; init; } = string.Empty;
        public string Value { get; init; } = "0";
        public string IconCssClass { get; init; } = "fa-solid fa-chart-simple";
        public string Tone { get; init; } = "blue";
    }

    public sealed class DashboardStatusCountDto
    {
        public string Status { get; init; } = string.Empty;
        public int Count { get; init; }
    }

    public sealed class DashboardRecentItemDto
    {
        public string Title { get; init; } = string.Empty;
        public string Subtitle { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }
        public string Route { get; init; } = string.Empty;
    }

    public sealed class DashboardDto
    {
        public string Title { get; init; } = string.Empty;
        public string Subtitle { get; init; } = string.Empty;
        public IReadOnlyList<DashboardMetricDto> Metrics { get; init; } = Array.Empty<DashboardMetricDto>();
        public IReadOnlyList<DashboardStatusCountDto> StatusCounts { get; init; } = Array.Empty<DashboardStatusCountDto>();
        public IReadOnlyList<DashboardRecentItemDto> RecentItems { get; init; } = Array.Empty<DashboardRecentItemDto>();
        public string EmptyStateMessage { get; init; } = "No records found yet.";
    }
}
