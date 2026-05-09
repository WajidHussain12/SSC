using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class RolePermission : AuditableEntity
    {
        public Guid RoleId { get; set; }

        public Guid PermissionId { get; set; }

        public Permission Permission { get; set; } = null!;

        public Guid? ScreenId { get; set; }

        public Screen? Screen { get; set; }

        public PermissionEffect Effect { get; set; } = PermissionEffect.Allow;

        public DateTimeOffset GrantedAt { get; set; }

        public Guid? GrantedByUserId { get; set; }
    }
}
