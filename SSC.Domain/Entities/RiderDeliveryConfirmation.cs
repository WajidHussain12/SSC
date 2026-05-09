using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class RiderDeliveryConfirmation : AuditableEntity
    {
        public Guid BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment BmuRiderAssignment { get; set; } = null!;

        public Guid? RiderJourneyId { get; set; }

        public RiderJourney? RiderJourney { get; set; }

        public Guid RiderId { get; set; }

        public Rider Rider { get; set; } = null!;

        public Guid RiderUserId { get; set; }

        public DateTimeOffset DeliveredAt { get; set; }

        public string? LabRepresentativeName { get; set; }

        public string? Remarks { get; set; }
    }
}
