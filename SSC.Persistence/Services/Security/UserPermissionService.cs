using Microsoft.EntityFrameworkCore;
using SSC.Application.Interfaces.Security;
using SSC.Domain.Constants;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Security
{
    internal sealed class UserPermissionService : IUserPermissionService
    {
        private readonly ApplicationDbContext _dbContext;

        public UserPermissionService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> HasPermissionAsync(
            Guid userId,
            string permissionCode,
            string? screenCode = null,
            CancellationToken cancellationToken = default)
        {
            if (await IsAdminAsync(userId, cancellationToken))
            {
                return true;
            }

            var permission = await _dbContext.Permissions
                .Where(entity =>
                    entity.Code == permissionCode &&
                    entity.IsActive &&
                    !entity.IsDeleted)
                .Select(entity => new { entity.Id })
                .SingleOrDefaultAsync(cancellationToken);

            if (permission is null)
            {
                return false;
            }

            var screenId = await ResolveScreenIdAsync(screenCode, cancellationToken);
            var userOverrides = await _dbContext.UserPermissions
                .Where(entity =>
                    entity.UserId == userId &&
                    entity.PermissionId == permission.Id &&
                    entity.IsActive &&
                    !entity.IsDeleted &&
                    (screenId == null || entity.ScreenId == null || entity.ScreenId == screenId))
                .Select(entity => entity.Effect)
                .ToArrayAsync(cancellationToken);

            if (userOverrides.Contains(PermissionEffect.Deny))
            {
                return false;
            }

            if (userOverrides.Contains(PermissionEffect.Allow))
            {
                return true;
            }

            var roleIds = await _dbContext.UserRoles
                .Where(entity => entity.UserId == userId)
                .Select(entity => entity.RoleId)
                .ToArrayAsync(cancellationToken);

            return await _dbContext.RolePermissions
                .AnyAsync(entity =>
                    roleIds.Contains(entity.RoleId) &&
                    entity.PermissionId == permission.Id &&
                    entity.Effect == PermissionEffect.Allow &&
                    entity.IsActive &&
                    !entity.IsDeleted &&
                    (screenId == null || entity.ScreenId == null || entity.ScreenId == screenId),
                    cancellationToken);
        }

        private async Task<bool> IsAdminAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _dbContext.UserRoles
                .Join(
                    _dbContext.Roles,
                    userRole => userRole.RoleId,
                    role => role.Id,
                    (userRole, role) => new { userRole.UserId, role.Name })
                .AnyAsync(
                    entity => entity.UserId == userId && entity.Name == SystemRoles.Admin,
                    cancellationToken);
        }

        private async Task<Guid?> ResolveScreenIdAsync(
            string? screenCode,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(screenCode))
            {
                return null;
            }

            return await _dbContext.Screens
                .Where(entity => entity.Code == screenCode)
                .Select(entity => (Guid?)entity.Id)
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
