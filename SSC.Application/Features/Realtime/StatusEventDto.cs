namespace SSC.Application.Features.Realtime
{
    public sealed class StatusEventDto
    {
        public string EventType { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string Scope { get; init; } = string.Empty;
        public Guid? BmuId { get; init; }
        public Guid? LaboratoryId { get; init; }
        public Guid? RiderId { get; init; }
        public Guid? UserId { get; init; }
        public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
    }
}
