using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class RiderJourney : AuditableEntity
    {
        public Guid BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment BmuRiderAssignment { get; set; } = null!;

        public Guid RiderId { get; set; }

        public Rider Rider { get; set; } = null!;

        public Guid RiderUserId { get; set; }

        public JourneyStatus Status { get; set; } = JourneyStatus.NotStarted;

        public DateTimeOffset? StartedAt { get; set; }

        public DateTimeOffset? DeliveredByRiderAt { get; set; }

        public DateTimeOffset? LabConfirmedAt { get; set; }

        public int? TargetMinutes { get; set; }

        public int? DurationMinutes { get; set; }

        public DeliveryTimingStatus TimingStatus { get; set; } = DeliveryTimingStatus.Pending;

        public string? Remarks { get; set; }

        public ICollection<RiderJourneyTracking> TrackingPoints { get; set; } = new List<RiderJourneyTracking>();
    }
}
