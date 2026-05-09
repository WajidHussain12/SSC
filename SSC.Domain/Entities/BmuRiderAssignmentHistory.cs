using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class BmuRiderAssignmentHistory : AppendOnlyEntity
    {
        public Guid BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment BmuRiderAssignment { get; set; } = null!;

        public Guid? PickupRequestId { get; set; }

        public PickupRequest? PickupRequest { get; set; }

        public Guid? RiderId { get; set; }

        public Guid? BmuId { get; set; }

        public Guid? LaboratoryId { get; set; }

        public Guid? OldRiderId { get; set; }

        public Guid? NewRiderId { get; set; }

        public string? OldStatus { get; set; }

        public string? NewStatus { get; set; }

        public AssignmentHistoryActionType ActionType { get; set; }

        public string? Reason { get; set; }

        public Guid PerformedByUserId { get; set; }

        public string PerformedByRole { get; set; } = string.Empty;

        public WorkflowPlatform Platform { get; set; } = WorkflowPlatform.Web;
    }
}
