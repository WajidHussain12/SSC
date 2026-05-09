namespace SSC.Application.Features.Tracking
{
    public sealed class SampleTrackingRequestDto
    {
        public string? TicketNumber { get; init; }
        public string? BarcodeValue { get; init; }
        public string? CNNumber { get; init; }
    }

    public sealed class TrackingTimelineItemDto
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTimeOffset? OccurredAt { get; init; }
        public string IconCssClass { get; init; } = "fa-solid fa-circle";
    }

    public sealed class SampleTrackingDto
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
        public IReadOnlyList<TrackingTimelineItemDto> Timeline { get; init; } = Array.Empty<TrackingTimelineItemDto>();
    }
}
