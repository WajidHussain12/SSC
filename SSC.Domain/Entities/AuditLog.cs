using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class AuditLog : AppendOnlyEntity
    {
        public string EntityName { get; set; } = string.Empty;

        public Guid? EntityId { get; set; }

        public AuditActionType ActionType { get; set; }

        public Guid? UserId { get; set; }

        public DateTimeOffset OccurredAt { get; set; }

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }

        public string? Remarks { get; set; }

        public string? IpAddress { get; set; }
    }
}
