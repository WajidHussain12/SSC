using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SSC.Application.Interfaces.Seeding;
using SSC.Domain.Constants;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.IdentityModels;
using SSC.Persistence.Options;

namespace SSC.Persistence.Seeding
{
    internal sealed class DatabaseSeeder : IDatabaseSeeder
    {
        private const string SeedActor = "SystemSeeder";

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SeedSettings _seedSettings;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(
            ApplicationDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<SeedSettings> seedSettings,
            ILogger<DatabaseSeeder> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _seedSettings = seedSettings.Value;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting database seed.");

            await SeedRolesAsync(cancellationToken);
            await SeedPermissionsAsync(cancellationToken);
            await SeedScreensAsync(cancellationToken);
            await SeedMenuItemsAsync(cancellationToken);
            await SeedRolePermissionsAsync(cancellationToken);
            await SeedDefaultAdminAsync(cancellationToken);

            _logger.LogInformation("Database seed completed.");
        }

        private async Task SeedRolesAsync(CancellationToken cancellationToken)
        {
            foreach (var definition in SecuritySeedDefinitions.Roles)
            {
                var role = await _roleManager.FindByNameAsync(definition.Name);

                if (role is null)
                {
                    role = new ApplicationRole
                    {
                        Name = definition.Name,
                        Description = definition.Description,
                        IsSystemRole = true,
                        CreatedAt = DateTimeOffset.UtcNow,
                        CreatedBy = SeedActor,
                        IsActive = true
                    };

                    var createResult = await _roleManager.CreateAsync(role);
                    ThrowIfIdentityFailed(createResult, $"Unable to create role '{definition.Name}'.");
                    continue;
                }

                var shouldUpdate = false;

                if (!string.Equals(role.Description, definition.Description, StringComparison.Ordinal))
                {
                    role.Description = definition.Description;
                    shouldUpdate = true;
                }

                if (!role.IsSystemRole)
                {
                    role.IsSystemRole = true;
                    shouldUpdate = true;
                }

                if (!role.IsActive || role.IsDeleted)
                {
                    role.IsActive = true;
                    role.IsDeleted = false;
                    shouldUpdate = true;
                }

                if (shouldUpdate)
                {
                    role.UpdatedAt = DateTimeOffset.UtcNow;
                    role.UpdatedBy = SeedActor;
                    var updateResult = await _roleManager.UpdateAsync(role);
                    ThrowIfIdentityFailed(updateResult, $"Unable to update role '{definition.Name}'.");
                }
            }

            _logger.LogInformation("Role seed checked {RoleCount} roles.", SecuritySeedDefinitions.Roles.Length);
        }

        private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
        {
            var existingPermissions = await _dbContext.Permissions
                .ToDictionaryAsync(entity => entity.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            foreach (var definition in SecuritySeedDefinitions.Permissions)
            {
                if (!existingPermissions.TryGetValue(definition.Code, out var permission))
                {
                    permission = new Permission();
                    _dbContext.Permissions.Add(permission);
                    existingPermissions[definition.Code] = permission;
                }

                permission.Code = definition.Code;
                permission.Name = definition.Name;
                permission.Module = definition.Module;
                permission.Description = definition.Description;
                permission.IsScreenPermission = definition.IsScreenPermission;
                permission.IsActive = true;
                permission.IsDeleted = false;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permission seed checked {PermissionCount} permissions.", SecuritySeedDefinitions.Permissions.Length);
        }

        private async Task SeedScreensAsync(CancellationToken cancellationToken)
        {
            var existingScreens = await _dbContext.Screens
                .ToDictionaryAsync(entity => entity.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            foreach (var definition in SecuritySeedDefinitions.Screens)
            {
                if (!existingScreens.TryGetValue(definition.Code, out var screen))
                {
                    screen = new Screen();
                    _dbContext.Screens.Add(screen);
                    existingScreens[definition.Code] = screen;
                }

                screen.Code = definition.Code;
                screen.Name = definition.Name;
                screen.Module = definition.Module;
                screen.AreaName = definition.AreaName;
                screen.ControllerName = definition.ControllerName;
                screen.ActionName = definition.ActionName;
                screen.Route = definition.Route;
                screen.IconCssClass = definition.IconCssClass;
                screen.SortOrder = definition.SortOrder;
                screen.IsActive = true;
                screen.IsDeleted = false;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Screen seed checked {ScreenCount} screens.", SecuritySeedDefinitions.Screens.Length);
        }

        private async Task SeedMenuItemsAsync(CancellationToken cancellationToken)
        {
            var screens = await _dbContext.Screens
                .ToDictionaryAsync(entity => entity.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            var menuItems = await _dbContext.MenuItems
                .ToDictionaryAsync(entity => entity.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            foreach (var definition in SecuritySeedDefinitions.MenuItems)
            {
                if (!menuItems.TryGetValue(definition.Code, out var menuItem))
                {
                    menuItem = new MenuItem();
                    _dbContext.MenuItems.Add(menuItem);
                    menuItems[definition.Code] = menuItem;
                }

                menuItem.Code = definition.Code;
                menuItem.Title = definition.Title;
                menuItem.Route = definition.Route;
                menuItem.IconCssClass = definition.IconCssClass;
                menuItem.SortOrder = definition.SortOrder;
                menuItem.IsVisible = definition.IsVisible;
                menuItem.IsActive = true;
                menuItem.IsDeleted = false;
                menuItem.ScreenId = ResolveScreenId(definition.ScreenCode, screens);
                menuItem.ParentMenuItemId = ResolveParentMenuItemId(definition.ParentCode, menuItems);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Menu seed checked {MenuCount} menu items.", SecuritySeedDefinitions.MenuItems.Length);
        }

        private async Task SeedRolePermissionsAsync(CancellationToken cancellationToken)
        {
            var roles = await _roleManager.Roles
                .ToDictionaryAsync(role => role.Name!, StringComparer.OrdinalIgnoreCase, cancellationToken);

            var permissions = await _dbContext.Permissions
                .ToDictionaryAsync(permission => permission.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            var existingRolePermissions = await _dbContext.RolePermissions
                .Select(entity => new { entity.RoleId, entity.PermissionId })
                .ToListAsync(cancellationToken);

            var existingKeys = existingRolePermissions
                .Select(entity => CreateRolePermissionKey(entity.RoleId, entity.PermissionId))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var (roleName, permissionCodes) in SecuritySeedDefinitions.RolePermissionCodes)
            {
                if (!roles.TryGetValue(roleName, out var role))
                {
                    throw new InvalidOperationException($"Role '{roleName}' must exist before role permissions are seeded.");
                }

                foreach (var permissionCode in permissionCodes)
                {
                    if (!permissions.TryGetValue(permissionCode, out var permission))
                    {
                        throw new InvalidOperationException($"Permission '{permissionCode}' must exist before role permissions are seeded.");
                    }

                    var key = CreateRolePermissionKey(role.Id, permission.Id);

                    if (existingKeys.Contains(key))
                    {
                        continue;
                    }

                    _dbContext.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permission.Id,
                        Effect = PermissionEffect.Allow,
                        GrantedAt = DateTimeOffset.UtcNow,
                        IsActive = true
                    });

                    existingKeys.Add(key);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Role-permission seed checked mappings for {RoleCount} roles.", SecuritySeedDefinitions.RolePermissionCodes.Count);
        }

        private async Task SeedDefaultAdminAsync(CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_seedSettings.AdminEmail) ||
                string.IsNullOrWhiteSpace(_seedSettings.AdminPassword))
            {
                _logger.LogWarning(
                    "Default Admin user seed skipped because SeedSettings:AdminEmail or SeedSettings:AdminPassword is missing.");
                return;
            }

            var adminUser = await _userManager.FindByEmailAsync(_seedSettings.AdminEmail);
            var fullName = string.IsNullOrWhiteSpace(_seedSettings.AdminFullName)
                ? "System Administrator"
                : _seedSettings.AdminFullName.Trim();

            if (adminUser is null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = _seedSettings.AdminEmail,
                    Email = _seedSettings.AdminEmail,
                    EmailConfirmed = true,
                    FullName = fullName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = SeedActor,
                    IsActive = true
                };

                var createResult = await _userManager.CreateAsync(adminUser, _seedSettings.AdminPassword);
                ThrowIfIdentityFailed(createResult, "Unable to create default Admin user.");
            }
            else if (!adminUser.IsActive || adminUser.IsDeleted)
            {
                adminUser.IsActive = true;
                adminUser.IsDeleted = false;
                adminUser.UpdatedAt = DateTimeOffset.UtcNow;
                adminUser.UpdatedBy = SeedActor;
                var updateResult = await _userManager.UpdateAsync(adminUser);
                ThrowIfIdentityFailed(updateResult, "Unable to update default Admin user.");
            }

            if (!await _userManager.IsInRoleAsync(adminUser, SystemRoles.Admin))
            {
                var roleResult = await _userManager.AddToRoleAsync(adminUser, SystemRoles.Admin);
                ThrowIfIdentityFailed(roleResult, "Unable to assign Admin role to default Admin user.");
            }

            var profile = await _dbContext.UserProfiles
                .SingleOrDefaultAsync(entity => entity.UserId == adminUser.Id, cancellationToken);

            if (profile is null)
            {
                profile = new UserProfile
                {
                    UserId = adminUser.Id,
                    UserType = UserType.Admin,
                    FullName = fullName,
                    Email = adminUser.Email ?? _seedSettings.AdminEmail,
                    ContactNumber = adminUser.PhoneNumber,
                    IsActive = true
                };

                _dbContext.UserProfiles.Add(profile);
            }
            else
            {
                profile.UserType = UserType.Admin;
                profile.FullName = fullName;
                profile.Email = adminUser.Email ?? _seedSettings.AdminEmail;
                profile.ContactNumber = adminUser.PhoneNumber;
                profile.IsActive = true;
                profile.IsDeleted = false;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Default Admin user seed checked.");
        }

        private static Guid? ResolveScreenId(
            string? screenCode,
            IReadOnlyDictionary<string, Screen> screens)
        {
            if (string.IsNullOrWhiteSpace(screenCode))
            {
                return null;
            }

            if (!screens.TryGetValue(screenCode, out var screen))
            {
                throw new InvalidOperationException($"Screen '{screenCode}' must exist before menu items are seeded.");
            }

            return screen.Id;
        }

        private static Guid? ResolveParentMenuItemId(
            string? parentCode,
            IReadOnlyDictionary<string, MenuItem> menuItems)
        {
            if (string.IsNullOrWhiteSpace(parentCode))
            {
                return null;
            }

            if (!menuItems.TryGetValue(parentCode, out var parentMenuItem))
            {
                throw new InvalidOperationException($"Parent menu item '{parentCode}' must exist before child menu items are seeded.");
            }

            return parentMenuItem.Id;
        }

        private static string CreateRolePermissionKey(Guid roleId, Guid permissionId)
        {
            return $"{roleId:N}:{permissionId:N}";
        }

        private static void ThrowIfIdentityFailed(IdentityResult result, string message)
        {
            if (result.Succeeded)
            {
                return;
            }

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message} {errors}");
        }
    }
}
