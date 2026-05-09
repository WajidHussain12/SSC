namespace SSC.Application.Features.Admin.Access.DTOs
{
    public sealed class RoleAccessDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public bool IsSystemRole { get; init; }
        public bool IsActive { get; init; }
        public int PermissionCount { get; init; }
    }

    public sealed class PermissionAccessDto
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
