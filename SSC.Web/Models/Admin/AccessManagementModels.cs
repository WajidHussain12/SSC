namespace SSC.Web.Models.Admin
{
    public sealed class RoleAccessViewModel
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public bool IsSystemRole { get; init; }
        public bool IsActive { get; init; }
        public int PermissionCount { get; init; }
    }

    public sealed class PermissionAccessViewModel
    {
        public Guid Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string Module { get; init; } = string.Empty;
        public bool IsScreenPermission { get; init; }
        public bool IsActive { get; init; }
        public int RoleCount { get; init; }
    }
}
