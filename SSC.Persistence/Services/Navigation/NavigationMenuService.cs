using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Navigation.DTOs;
using SSC.Application.Interfaces.Navigation;
using SSC.Application.Interfaces.Security;
using SSC.Domain.Constants;
using SSC.Domain.Entities;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Navigation
{
    internal sealed class NavigationMenuService : INavigationMenuService
    {
        private static readonly IReadOnlyDictionary<string, string> ScreenPermissionMap =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Admin.Dashboard"] = SystemPermissions.AdminDashboardView,
                ["Admin.Users"] = SystemPermissions.AdminUsersView,
                // Per-role registration screens share Admin.Users permission (same view).
                ["Admin.BmuAdmins"] = SystemPermissions.AdminUsersView,
                ["Admin.BmuStaff"] = SystemPermissions.AdminUsersView,
                ["Admin.LabStaff"] = SystemPermissions.AdminUsersView,
                ["Admin.ProjectManagers"] = SystemPermissions.AdminUsersView,
                ["Admin.Roles"] = SystemPermissions.AdminRolesView,
                ["Admin.Permissions"] = SystemPermissions.AdminPermissionsManage,
                ["Admin.Bmus"] = SystemPermissions.AdminBmusView,
                ["Admin.Riders"] = SystemPermissions.AdminRidersView,
                ["Admin.Laboratories"] = SystemPermissions.AdminLaboratoriesView,
                ["Admin.Reports"] = SystemPermissions.AdminReportsView,
                ["ProjectManager.Dashboard"] = SystemPermissions.ProjectManagerDashboardView,
                ["ProjectManager.Assignments"] = SystemPermissions.ProjectManagerAssignmentsView,
                ["ProjectManager.TargetTimes"] = SystemPermissions.ProjectManagerTargetTimesView,
                ["ProjectManager.AutoAssignments"] = SystemPermissions.ProjectManagerAutoAssignmentsView,
                ["ProjectManager.Monitoring"] = SystemPermissions.ProjectManagerMonitoringView,
                ["ProjectManager.Reports"] = SystemPermissions.ProjectManagerReportsView,
                ["BmuAdmin.Dashboard"] = SystemPermissions.BmuAdminDashboardView,
                ["BmuAdmin.Users"] = SystemPermissions.BmuAdminUsersView,
                ["BmuStaff.Dashboard"] = SystemPermissions.BmuDashboardView,
                ["BmuStaff.SampleRegistration"] = SystemPermissions.BmuSampleRegistrationView,
                ["BmuStaff.BarcodeScan"] = SystemPermissions.BmuBarcodeScanCreate,
                ["BmuStaff.Status"] = SystemPermissions.BmuStatusView,
                ["Rider.Dashboard"] = SystemPermissions.RiderDashboardView,
                ["Rider.Assignments"] = SystemPermissions.RiderAssignmentsView,
                ["Rider.Pickup"] = SystemPermissions.RiderPickupScan,
                ["Rider.LabHandover"] = SystemPermissions.RiderLabArrived,
                ["LabStaff.Dashboard"] = SystemPermissions.LaboratoryDashboardView,
                ["LabStaff.Receipt"] = SystemPermissions.LaboratoryReceiptView,
                ["LabStaff.Reports"] = SystemPermissions.LaboratoryReportView,
                ["LabStaff.Notifications"] = SystemPermissions.LaboratoryNotificationsSend
            };

        private readonly ApplicationDbContext _dbContext;
        private readonly IUserPermissionService _permissionService;

        public NavigationMenuService(
            ApplicationDbContext dbContext,
            IUserPermissionService permissionService)
        {
            _dbContext = dbContext;
            _permissionService = permissionService;
        }

        public async Task<IReadOnlyList<NavigationMenuItemDto>> GetMenuAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var isAdmin = await IsAdminAsync(userId, cancellationToken);
            var menuItems = await _dbContext.MenuItems
                .Include(entity => entity.Screen)
                .Where(entity => entity.IsActive && !entity.IsDeleted && entity.IsVisible)
                .OrderBy(entity => entity.SortOrder)
                .ThenBy(entity => entity.Title)
                .ToListAsync(cancellationToken);

            var allowedIds = new HashSet<Guid>();

            foreach (var menuItem in menuItems.Where(entity => entity.ScreenId.HasValue))
            {
                if (isAdmin || await IsMenuItemAllowedAsync(userId, menuItem, cancellationToken))
                {
                    allowedIds.Add(menuItem.Id);
                }
            }

            foreach (var root in menuItems.Where(entity => !entity.ScreenId.HasValue))
            {
                if (menuItems.Any(child => child.ParentMenuItemId == root.Id && allowedIds.Contains(child.Id)))
                {
                    allowedIds.Add(root.Id);
                }
            }

            return menuItems
                .Where(entity => entity.ParentMenuItemId is null && allowedIds.Contains(entity.Id))
                .OrderBy(entity => entity.SortOrder)
                .ThenBy(entity => entity.Title)
                .Select(entity => BuildMenuItem(entity, menuItems, allowedIds))
                .ToArray();
        }

        private async Task<bool> IsMenuItemAllowedAsync(
            Guid userId,
            MenuItem menuItem,
            CancellationToken cancellationToken)
        {
            var screenCode = menuItem.Screen?.Code;

            if (string.IsNullOrWhiteSpace(screenCode) ||
                !ScreenPermissionMap.TryGetValue(screenCode, out var permissionCode))
            {
                return false;
            }

            return await _permissionService.HasPermissionAsync(
                userId,
                permissionCode,
                screenCode,
                cancellationToken);
        }

        private static NavigationMenuItemDto BuildMenuItem(
            MenuItem menuItem,
            IReadOnlyCollection<MenuItem> allMenuItems,
            IReadOnlySet<Guid> allowedIds)
        {
            return new NavigationMenuItemDto
            {
                Code = menuItem.Code,
                Title = menuItem.Title,
                Route = menuItem.Route,
                IconCssClass = menuItem.IconCssClass,
                SortOrder = menuItem.SortOrder,
                Children = allMenuItems
                    .Where(child => child.ParentMenuItemId == menuItem.Id && allowedIds.Contains(child.Id))
                    .OrderBy(child => child.SortOrder)
                    .ThenBy(child => child.Title)
                    .Select(child => BuildMenuItem(child, allMenuItems, allowedIds))
                    .ToArray()
            };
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
    }
}
