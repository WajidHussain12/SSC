using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class NotificationTemplate : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public NotificationType Type { get; set; }

        public NotificationChannel Channel { get; set; }

        public string? SubjectTemplate { get; set; }

        public string BodyTemplate { get; set; } = string.Empty;
    }
}
