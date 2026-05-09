using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class BmuRiderAssignment : AuditableEntity
    {
        public string AssignmentNumber { get; set; } = string.Empty;

        public Guid RiderId { get; set; }

        public Rider Rider { get; set; } = null!;

        public Guid RiderUserId { get; set; }

        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public Guid AssignedByProjectManagerUserId { get; set; }

        public DateTimeOffset AssignedAt { get; set; }

        public BmuRiderAssignmentStatus Status { get; set; } = BmuRiderAssignmentStatus.Assigned;

        public bool IsAutoAssigned { get; set; }

        public Guid? AutoAssignmentRuleId { get; set; }

        public RiderBmuAutoAssignmentRule? AutoAssignmentRule { get; set; }

        public DateTimeOffset? StartedAt { get; set; }

        public DateTimeOffset? PickupCompletedAt { get; set; }

        public DateTimeOffset? DepartedToLabAt { get; set; }

        public DateTimeOffset? ArrivedAtLabAt { get; set; }

        public DateTimeOffset? LabConfirmedAt { get; set; }

        public int? TargetDeliveryMinutes { get; set; }

        public DateTimeOffset? TargetDeliveryDeadline { get; set; }

        public DeliveryTimingStatus TimingStatus { get; set; } = DeliveryTimingStatus.Pending;

        public ICollection<BmuRiderAssignmentItem> Items { get; set; } = new List<BmuRiderAssignmentItem>();

        public RiderJourney? RiderJourney { get; set; }

        public ICollection<PickupRequest> PickupRequests { get; set; } = new List<PickupRequest>();

        public ICollection<BmuRiderAssignmentHistory> AssignmentHistories { get; set; } = new List<BmuRiderAssignmentHistory>();
    }
}
