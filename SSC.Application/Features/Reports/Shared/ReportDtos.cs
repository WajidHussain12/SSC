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

        // BRD §9.2 filters
        public string? TestType { get; init; }            // HIV, HEP, TB
        public string? SmsStatus { get; init; }           // Sent, NotSent, Failed, Pending, Skipped
        public string? DamageStatus { get; init; }        // Reported, NotReported
        public string? GeofenceStatus { get; init; }      // Inside, Outside, Override, NotCaptured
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
        public string RiderCode { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }

        // BRD §9.2 / §10 listing fields
        public string TestType { get; init; } = string.Empty;
        public string Feedback { get; init; } = string.Empty;
        public string SmsStatus { get; init; } = string.Empty;
        public string PickupGeofenceStatus { get; init; } = string.Empty;
        public string DeliveryGeofenceStatus { get; init; } = string.Empty;
        public decimal? PickupDistanceMeters { get; init; }
        public decimal? DeliveryDistanceMeters { get; init; }
        public decimal? RouteDistanceMeters { get; init; }
        public string Platform { get; init; } = string.Empty;
    }
}
