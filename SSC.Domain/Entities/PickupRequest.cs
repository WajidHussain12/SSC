using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class PickupRequest : AuditableEntity
    {
        public string RequestNumber { get; set; } = string.Empty;

        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid? LaboratoryId { get; set; }

        public Laboratory? Laboratory { get; set; }

        public Guid RequestedByUserId { get; set; }

        public DateTimeOffset RequestedAt { get; set; }

        public PickupRequestStatus Status { get; set; } = PickupRequestStatus.PickupRequested;

        public Guid? BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment? BmuRiderAssignment { get; set; }

        public DateTimeOffset? AssignedAt { get; set; }

        public DateTimeOffset? PickedUpAt { get; set; }

        public DateTimeOffset? InTransitAt { get; set; }

        public DateTimeOffset? DeliveredAt { get; set; }

        public DateTimeOffset? LabConfirmedAt { get; set; }

        public DateTimeOffset? ResultNotifiedAt { get; set; }

        public DateTimeOffset? CompletedAt { get; set; }

        public DateTimeOffset? CancelledAt { get; set; }

        public Guid? CancelledByUserId { get; set; }

        public string? CancellationRole { get; set; }

        public string? CancellationReason { get; set; }

        public bool IsCancelled { get; set; }

        public bool IsUrgent { get; set; }

        public string? Remarks { get; set; }

        public WorkflowPlatform Platform { get; set; } = WorkflowPlatform.Web;

        public string? ClientActionId { get; set; }

        public string? IdempotencyKey { get; set; }
    }
}
