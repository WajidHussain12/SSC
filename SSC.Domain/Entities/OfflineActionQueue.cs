using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class OfflineActionQueue : AuditableEntity
    {
        public string ClientActionId { get; set; } = string.Empty;

        public string? IdempotencyKey { get; set; }

        public Guid UserId { get; set; }

        public string Role { get; set; } = string.Empty;

        public WorkflowPlatform Platform { get; set; } = WorkflowPlatform.Web;

        public string? DeviceId { get; set; }

        public OfflineActionType ActionType { get; set; }

        public string EntityType { get; set; } = string.Empty;

        public Guid? EntityId { get; set; }

        public string PayloadJson { get; set; } = string.Empty;

        public DateTimeOffset CapturedAt { get; set; }

        public DateTimeOffset ServerReceivedAt { get; set; }

        public DateTimeOffset? ProcessedAt { get; set; }

        public OfflineActionStatus Status { get; set; } = OfflineActionStatus.Pending;

        public int RetryCount { get; set; }

        public string? LastError { get; set; }

        public string? ConflictReason { get; set; }
    }
}
