using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Admin.Access.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;
using SSC.Persistence.Context;
using SSC.Persistence.IdentityModels;

namespace SSC.Persistence.Services.Admin
{
    public sealed class AdminAccessService : IAdminAccessService
    {
        private readonly ApplicationDbContext _context;

        public AdminAccessService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<RoleAccessDto>>> GetRolesAsync(
            CancellationToken cancellationToken = default)
        {
            var roles = await _context.Set<ApplicationRole>()
                .AsNoTracking()
                .Where(role => !role.IsDeleted)
                .GroupJoin(
                    _context.RolePermissions.AsNoTracking().Where(rolePermission => !rolePermission.IsDeleted),
                    role => role.Id,
                    rolePermission => rolePermission.RoleId,
                    (role, rolePermissions) => new RoleAccessDto
                    {
                        Id = role.Id,
                        Name = role.Name ?? string.Empty,
                        Description = role.Description,
                        IsSystemRole = role.IsSystemRole,
                        IsActive = role.IsActive,
                        PermissionCount = rolePermissions.Count()
                    })
                .OrderBy(role => role.Name)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RoleAccessDto>>.Ok(roles);
        }

        public async Task<Result<IReadOnlyList<PermissionAccessDto>>> GetPermissionsAsync(
            CancellationToken cancellationToken = default)
        {
            var permissions = await _context.Permissions
                .AsNoTracking()
                .Where(permission => !permission.IsDeleted)
                .Select(permission => new PermissionAccessDto
                {
                    Id = permission.Id,
                    Code = permission.Code,
                    Name = permission.Name,
                    Description = permission.Description,
                    Module = permission.Module,
                    IsScreenPermission = permission.IsScreenPermission,
                    IsActive = permission.IsActive,
                    RoleCount = permission.RolePermissions.Count(rolePermission => !rolePermission.IsDeleted)
                })
                .OrderBy(permission => permission.Module)
                .ThenBy(permission => permission.Code)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PermissionAccessDto>>.Ok(permissions);
        }
    }
}
