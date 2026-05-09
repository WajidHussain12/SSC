using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class Screen : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public string? AreaName { get; set; }

        public string? ControllerName { get; set; }

        public string? ActionName { get; set; }

        public string? Route { get; set; }

        public string? IconCssClass { get; set; }

        public int SortOrder { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    }
}
