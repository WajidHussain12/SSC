namespace SSC.Application.Features.Reports.Shared
{
    public sealed class ReportFilterDto
    {
        public DateTimeOffset? DateFrom { get; init; }
        public DateTimeOffset? DateTo { get; init; }
        public string? Status { get; init; }
        public Guid? BmuId { get; init; }
        public Guid? LaboratoryId { get; init; }
        public Guid? RiderId { get; init; }
        public string? Search { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 25;
    }

    public sealed class PagedResultDto<T>
    {
        public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
    }

    public sealed class ReportRowDto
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
}
