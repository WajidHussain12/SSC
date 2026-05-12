using SSC.Domain.Constants;

namespace SSC.Persistence.Seeding
{
    internal static class SecuritySeedDefinitions
    {
        public static readonly RoleSeedDefinition[] Roles =
        {
            new(SystemRoles.Admin, "Full system access, all registration forms, dashboards, permissions, and analytics."),
            new(SystemRoles.ProjectManager, "Network monitoring, BMU rider assignment, target times, auto assignment, and reports without user registration access."),
            new(SystemRoles.BmuAdmin, "Own-BMU user management and own-BMU user visibility."),
            new(SystemRoles.BmuStaff, "Own-BMU patient registration, barcode/CN scanning, and status tracking."),
            new(SystemRoles.Rider, "Assigned BMU pickup, scanning, departure, and lab handover tasks."),
            new(SystemRoles.LabStaff, "Assigned lab receipt/POD scanning, report upload, and patient notification actions.")
        };

        public static readonly PermissionSeedDefinition[] Permissions =
        {
            Permission(SystemPermissions.AdminDashboardView, "View Admin Dashboard", "Admin", "Access the Admin dashboard.", true),
            Permission(SystemPermissions.AdminUsersView, "View Users", "Admin", "View registered users."),
            Permission(SystemPermissions.AdminUsersCreate, "Create Users", "Admin", "Create BMU Admin, BMU Staff, Rider, Lab Staff, and Project Manager users."),
            Permission(SystemPermissions.AdminUsersEdit, "Edit Users", "Admin", "Edit registered users."),
            Permission(SystemPermissions.AdminRolesView, "View Roles", "Admin", "View application roles."),
            Permission(SystemPermissions.AdminRolesManage, "Manage Roles", "Admin", "Create and update roles."),
            Permission(SystemPermissions.AdminPermissionsManage, "Manage Permissions", "Admin", "Manage role and user permissions."),
            Permission(SystemPermissions.AdminBmusView, "View BMUs", "Admin", "View BMU records."),
            Permission(SystemPermissions.AdminBmusCreate, "Create BMUs", "Admin", "Create BMU records."),
            Permission(SystemPermissions.AdminBmusEdit, "Edit BMUs", "Admin", "Edit BMU records."),
            Permission(SystemPermissions.AdminRidersView, "View Riders", "Admin", "View rider records."),
            Permission(SystemPermissions.AdminRidersCreate, "Create Riders", "Admin", "Register riders."),
            Permission(SystemPermissions.AdminRidersEdit, "Edit Riders", "Admin", "Edit rider records."),
            Permission(SystemPermissions.AdminLaboratoriesView, "View Laboratories", "Admin", "View laboratory records."),
            Permission(SystemPermissions.AdminLaboratoriesCreate, "Create Laboratories", "Admin", "Create laboratory records."),
            Permission(SystemPermissions.AdminLaboratoriesEdit, "Edit Laboratories", "Admin", "Edit laboratory records."),
            Permission(SystemPermissions.AdminReportsView, "View Admin Reports", "Admin", "View system reports."),
            Permission(SystemPermissions.AdminAnalyticsView, "View Admin Analytics", "Admin", "View system analytics."),
            Permission(SystemPermissions.AdminSettingsManage, "Manage Settings", "Admin", "Manage application-level settings."),

            Permission(SystemPermissions.ProjectManagerDashboardView, "View Project Manager Dashboard", "ProjectManager", "Access the Project Manager dashboard.", true),
            Permission(SystemPermissions.ProjectManagerAssignmentsView, "View BMU Assignments", "ProjectManager", "View rider-to-BMU assignments."),
            Permission(SystemPermissions.ProjectManagerAssignmentsCreate, "Create BMU Assignments", "ProjectManager", "Assign riders to BMUs."),
            Permission(SystemPermissions.ProjectManagerAssignmentsUpdate, "Update BMU Assignments", "ProjectManager", "Update rider-to-BMU assignments."),
            Permission(SystemPermissions.ProjectManagerTargetTimesView, "View Target Times", "ProjectManager", "View BMU-to-lab target times."),
            Permission(SystemPermissions.ProjectManagerTargetTimesManage, "Manage Target Times", "ProjectManager", "Configure BMU-to-lab target times."),
            Permission(SystemPermissions.ProjectManagerMonitoringView, "View Network Monitoring", "ProjectManager", "Monitor BMU, rider, lab, and sample statuses."),
            Permission(SystemPermissions.ProjectManagerReportsView, "View Project Reports", "ProjectManager", "View reports and analytics for the network."),
            Permission(SystemPermissions.ProjectManagerAutoAssignmentsView, "View Auto Assignments", "ProjectManager", "View auto-assignment rules."),
            Permission(SystemPermissions.ProjectManagerAutoAssignmentsManage, "Manage Auto Assignments", "ProjectManager", "Configure rider-to-BMU auto-assignment rules."),

            Permission(SystemPermissions.BmuAdminDashboardView, "View BMU Admin Dashboard", "BmuAdmin", "Access the BMU Admin dashboard.", true),
            Permission(SystemPermissions.BmuAdminUsersView, "View Own BMU Users", "BmuAdmin", "View users under the same BMU."),
            Permission(SystemPermissions.BmuAdminUsersCreate, "Create Own BMU Users", "BmuAdmin", "Create users under the same BMU."),
            Permission(SystemPermissions.BmuAdminUsersEdit, "Edit Own BMU Users", "BmuAdmin", "Edit users under the same BMU."),

            Permission(SystemPermissions.BmuDashboardView, "View BMU Dashboard", "Bmu", "Access the BMU Staff dashboard.", true),
            Permission(SystemPermissions.BmuSampleRegistrationView, "View Sample Registration", "Bmu", "View patient/sample registration."),
            Permission(SystemPermissions.BmuSampleRegistrationCreate, "Create Sample Registration", "Bmu", "Register patients with barcode/CN samples."),
            Permission(SystemPermissions.BmuBarcodeScanCreate, "Scan BMU Barcode", "Bmu", "Scan barcode/CN values at BMU."),
            Permission(SystemPermissions.BmuStatusView, "View Own BMU Status", "Bmu", "View own-BMU sample status tracking."),

            Permission(SystemPermissions.RiderDashboardView, "View Rider Dashboard", "Rider", "Access the Rider dashboard.", true),
            Permission(SystemPermissions.RiderAssignmentsView, "View Rider Assignments", "Rider", "View assigned BMU tasks."),
            Permission(SystemPermissions.RiderPickupStart, "Start Pickup", "Rider", "Start pickup toward assigned BMU."),
            Permission(SystemPermissions.RiderPickupScan, "Scan Pickup Samples", "Rider", "Scan barcode/CN values at pickup."),
            Permission(SystemPermissions.RiderPickupComplete, "Complete Pickup", "Rider", "Complete pickup and depart to lab."),
            Permission(SystemPermissions.RiderLabArrived, "Mark Lab Arrival", "Rider", "Mark arrival or handover at lab."),
            Permission(SystemPermissions.RiderStatusView, "View Rider Status", "Rider", "View assigned task statuses."),

            Permission(SystemPermissions.LaboratoryDashboardView, "View Lab Dashboard", "Laboratory", "Access the Lab Staff dashboard.", true),
            Permission(SystemPermissions.LaboratoryReceiptView, "View Lab Receipt", "Laboratory", "View assigned lab sample receipts."),
            Permission(SystemPermissions.LaboratoryReceiptScan, "Scan Lab Receipt", "Laboratory", "Scan barcode/CN values for lab receipt."),
            Permission(SystemPermissions.LaboratoryReceiptConfirm, "Confirm Lab Receipt", "Laboratory", "Confirm received, missing, damaged, or rejected samples."),
            Permission(SystemPermissions.LaboratoryReportView, "View Lab Reports", "Laboratory", "View lab reports."),
            Permission(SystemPermissions.LaboratoryReportUpload, "Upload Lab Report", "Laboratory", "Upload report PDF metadata/path."),
            Permission(SystemPermissions.LaboratoryReportFinalize, "Finalize Lab Report", "Laboratory", "Finalize report upload for patient delivery."),
            Permission(SystemPermissions.LaboratoryNotificationsSend, "Send Lab Notifications", "Laboratory", "Send SMS/WhatsApp report notifications.")
        };

        public static readonly ScreenSeedDefinition[] Screens =
        {
            Screen("Admin.Dashboard", "Admin Dashboard", "Admin", "Admin", "Dashboard", "Index", "/Admin/Dashboard", "fa-solid fa-gauge", 10),
            Screen("Admin.Users", "User Registration", "Admin", "Admin", "Users", "Index", "/Admin/Users", "fa-solid fa-users-gear", 20),
            Screen("Admin.Roles", "Roles", "Admin", "Admin", "Roles", "Index", "/Admin/Roles", "fa-solid fa-user-shield", 30),
            Screen("Admin.Permissions", "Permissions", "Admin", "Admin", "Permissions", "Index", "/Admin/Permissions", "fa-solid fa-key", 40),
            Screen("Admin.Bmus", "BMUs", "Admin", "Admin", "Bmus", "Index", "/Admin/Bmus", "fa-solid fa-hospital", 50),
            Screen("Admin.Riders", "Riders", "Admin", "Admin", "Riders", "Index", "/Admin/Riders", "fa-solid fa-motorcycle", 60),
            Screen("Admin.Laboratories", "Laboratories", "Admin", "Admin", "Laboratories", "Index", "/Admin/Laboratories", "fa-solid fa-flask-vial", 70),
            Screen("Admin.Reports", "Admin Reports", "Admin", "Admin", "Reports", "Index", "/Admin/Reports", "fa-solid fa-chart-line", 80),
            // Per-role user creation screens — controllers exist (LabStaffController, etc.)
            // and all share ~/Areas/Admin/Views/UserManagement/Index.cshtml.
            Screen("Admin.BmuAdmins", "BMU Admin Registration", "Admin", "Admin", "BmuAdmins", "Index", "/Admin/BmuAdmins", "fa-solid fa-building-user", 22),
            Screen("Admin.BmuStaff", "BMU Staff Registration", "Admin", "Admin", "BmuStaff", "Index", "/Admin/BmuStaff", "fa-solid fa-house-medical", 24),
            Screen("Admin.LabStaff", "Lab Staff Registration", "Admin", "Admin", "LabStaff", "Index", "/Admin/LabStaff", "fa-solid fa-flask", 26),
            Screen("Admin.ProjectManagers", "Project Manager Registration", "Admin", "Admin", "ProjectManagers", "Index", "/Admin/ProjectManagers", "fa-solid fa-network-wired", 28),

            Screen("ProjectManager.Dashboard", "Project Manager Dashboard", "ProjectManager", "ProjectManager", "Dashboard", "Index", "/ProjectManager/Dashboard", "fa-solid fa-network-wired", 10),
            Screen("ProjectManager.Assignments", "BMU Assignments", "ProjectManager", "ProjectManager", "Assignments", "Index", "/ProjectManager/Assignments", "fa-solid fa-route", 20),
            Screen("ProjectManager.TargetTimes", "Target Times", "ProjectManager", "ProjectManager", "TargetTimes", "Index", "/ProjectManager/TargetTimes", "fa-solid fa-stopwatch", 30),
            Screen("ProjectManager.AutoAssignments", "Auto Assignments", "ProjectManager", "ProjectManager", "AutoAssignments", "Index", "/ProjectManager/AutoAssignments", "fa-solid fa-wand-magic-sparkles", 40),
            Screen("ProjectManager.Monitoring", "Network Monitoring", "ProjectManager", "ProjectManager", "Monitoring", "Index", "/ProjectManager/Monitoring", "fa-solid fa-eye", 50),
            Screen("ProjectManager.Reports", "Project Reports", "ProjectManager", "ProjectManager", "Reports", "Index", "/ProjectManager/Reports", "fa-solid fa-chart-simple", 60),

            Screen("BmuAdmin.Dashboard", "BMU Admin Dashboard", "BmuAdmin", "BmuAdmin", "Dashboard", "Index", "/BmuAdmin/Dashboard", "fa-solid fa-building-user", 10),
            Screen("BmuAdmin.Users", "Own BMU Users", "BmuAdmin", "BmuAdmin", "Users", "Index", "/BmuAdmin/Users", "fa-solid fa-user-plus", 20),

            Screen("BmuStaff.Dashboard", "BMU Staff Dashboard", "BmuStaff", "BmuStaff", "Dashboard", "Index", "/BmuStaff/Dashboard", "fa-solid fa-house-medical", 10),
            Screen("BmuStaff.SampleRegistration", "Sample Registration", "BmuStaff", "BmuStaff", "SampleRegistration", "Index", "/BmuStaff/SampleRegistration", "fa-solid fa-vial-circle-check", 20),
            Screen("BmuStaff.BarcodeScan", "Barcode Scan", "BmuStaff", "BmuStaff", "BarcodeScan", "Index", "/BmuStaff/BarcodeScan", "fa-solid fa-barcode", 30),
            Screen("BmuStaff.Status", "BMU Status", "BmuStaff", "BmuStaff", "Status", "Index", "/BmuStaff/Status", "fa-solid fa-list-check", 40),

            Screen("Rider.Dashboard", "Rider Dashboard", "Rider", "Rider", "Dashboard", "Index", "/Rider/Dashboard", "fa-solid fa-motorcycle", 10),
            Screen("Rider.Assignments", "Assigned BMUs", "Rider", "Rider", "Assignments", "Index", "/Rider/Assignments", "fa-solid fa-clipboard-list", 20),
            Screen("Rider.Pickup", "Pickup Scanning", "Rider", "Rider", "Pickup", "Index", "/Rider/Pickup", "fa-solid fa-barcode", 30),
            Screen("Rider.LabHandover", "Lab Handover", "Rider", "Rider", "LabHandover", "Index", "/Rider/LabHandover", "fa-solid fa-truck-medical", 40),

            Screen("LabStaff.Dashboard", "Lab Staff Dashboard", "LabStaff", "LabStaff", "Dashboard", "Index", "/LabStaff/Dashboard", "fa-solid fa-flask", 10),
            Screen("LabStaff.Receipt", "Lab Receipt", "LabStaff", "LabStaff", "Receipt", "Index", "/LabStaff/Receipt", "fa-solid fa-clipboard-check", 20),
            Screen("LabStaff.Reports", "Lab Reports", "LabStaff", "LabStaff", "Reports", "Index", "/LabStaff/Reports", "fa-solid fa-file-pdf", 30),
            Screen("LabStaff.Notifications", "Lab Notifications", "LabStaff", "LabStaff", "Notifications", "Index", "/LabStaff/Notifications", "fa-solid fa-paper-plane", 40)
        };

        public static readonly MenuItemSeedDefinition[] MenuItems =
        {
            Menu("Menu.Admin.Root", "Admin", "/Admin/Dashboard", "fa-solid fa-shield-halved", 10, true),
            Menu("Menu.Admin.Dashboard", "Dashboard", "/Admin/Dashboard", "fa-solid fa-gauge", 10, true, "Admin.Dashboard", "Menu.Admin.Root"),
            Menu("Menu.Admin.Users", "All Users", "/Admin/Users", "fa-solid fa-users-gear", 20, true, "Admin.Users", "Menu.Admin.Root"),
            Menu("Menu.Admin.BmuAdmins", "BMU Admins", "/Admin/BmuAdmins", "fa-solid fa-building-user", 22, true, "Admin.BmuAdmins", "Menu.Admin.Root"),
            Menu("Menu.Admin.BmuStaff", "BMU Staff", "/Admin/BmuStaff", "fa-solid fa-house-medical", 24, true, "Admin.BmuStaff", "Menu.Admin.Root"),
            Menu("Menu.Admin.LabStaff", "Lab Staff", "/Admin/LabStaff", "fa-solid fa-flask", 26, true, "Admin.LabStaff", "Menu.Admin.Root"),
            Menu("Menu.Admin.ProjectManagers", "Project Managers", "/Admin/ProjectManagers", "fa-solid fa-network-wired", 28, true, "Admin.ProjectManagers", "Menu.Admin.Root"),
            Menu("Menu.Admin.Roles", "Roles", "/Admin/Roles", "fa-solid fa-user-shield", 30, true, "Admin.Roles", "Menu.Admin.Root"),
            Menu("Menu.Admin.Permissions", "Permissions", "/Admin/Permissions", "fa-solid fa-key", 40, true, "Admin.Permissions", "Menu.Admin.Root"),
            Menu("Menu.Admin.Bmus", "BMUs", "/Admin/Bmus", "fa-solid fa-hospital", 50, true, "Admin.Bmus", "Menu.Admin.Root"),
            Menu("Menu.Admin.Riders", "Riders", "/Admin/Riders", "fa-solid fa-motorcycle", 60, true, "Admin.Riders", "Menu.Admin.Root"),
            Menu("Menu.Admin.Laboratories", "Laboratories", "/Admin/Laboratories", "fa-solid fa-flask-vial", 70, true, "Admin.Laboratories", "Menu.Admin.Root"),
            Menu("Menu.Admin.Reports", "Reports", "/Admin/Reports", "fa-solid fa-chart-line", 80, true, "Admin.Reports", "Menu.Admin.Root"),

            Menu("Menu.ProjectManager.Root", "Project Manager", "/ProjectManager/Dashboard", "fa-solid fa-network-wired", 20, true),
            Menu("Menu.ProjectManager.Dashboard", "Dashboard", "/ProjectManager/Dashboard", "fa-solid fa-network-wired", 10, true, "ProjectManager.Dashboard", "Menu.ProjectManager.Root"),
            Menu("Menu.ProjectManager.Assignments", "Assignments", "/ProjectManager/Assignments", "fa-solid fa-route", 20, true, "ProjectManager.Assignments", "Menu.ProjectManager.Root"),
            Menu("Menu.ProjectManager.TargetTimes", "Target Times", "/ProjectManager/TargetTimes", "fa-solid fa-stopwatch", 30, true, "ProjectManager.TargetTimes", "Menu.ProjectManager.Root"),
            Menu("Menu.ProjectManager.AutoAssignments", "Auto Assignments", "/ProjectManager/AutoAssignments", "fa-solid fa-wand-magic-sparkles", 40, true, "ProjectManager.AutoAssignments", "Menu.ProjectManager.Root"),
            Menu("Menu.ProjectManager.Monitoring", "Monitoring", "/ProjectManager/Monitoring", "fa-solid fa-eye", 50, true, "ProjectManager.Monitoring", "Menu.ProjectManager.Root"),
            Menu("Menu.ProjectManager.Reports", "Reports", "/ProjectManager/Reports", "fa-solid fa-chart-simple", 60, true, "ProjectManager.Reports", "Menu.ProjectManager.Root"),

            Menu("Menu.BmuAdmin.Root", "BMU Admin", "/BmuAdmin/Dashboard", "fa-solid fa-building-user", 30, true),
            Menu("Menu.BmuAdmin.Dashboard", "Dashboard", "/BmuAdmin/Dashboard", "fa-solid fa-building-user", 10, true, "BmuAdmin.Dashboard", "Menu.BmuAdmin.Root"),
            Menu("Menu.BmuAdmin.Users", "BMU Users", "/BmuAdmin/Users", "fa-solid fa-user-plus", 20, true, "BmuAdmin.Users", "Menu.BmuAdmin.Root"),

            Menu("Menu.BmuStaff.Root", "BMU Staff", "/BmuStaff/Dashboard", "fa-solid fa-house-medical", 40, true),
            Menu("Menu.BmuStaff.Dashboard", "Dashboard", "/BmuStaff/Dashboard", "fa-solid fa-house-medical", 10, true, "BmuStaff.Dashboard", "Menu.BmuStaff.Root"),
            Menu("Menu.BmuStaff.SampleRegistration", "Sample Registration", "/BmuStaff/SampleRegistration", "fa-solid fa-vial-circle-check", 20, true, "BmuStaff.SampleRegistration", "Menu.BmuStaff.Root"),
            Menu("Menu.BmuStaff.BarcodeScan", "Barcode Scan", "/BmuStaff/BarcodeScan", "fa-solid fa-barcode", 30, true, "BmuStaff.BarcodeScan", "Menu.BmuStaff.Root"),
            Menu("Menu.BmuStaff.Status", "Status", "/BmuStaff/Status", "fa-solid fa-list-check", 40, true, "BmuStaff.Status", "Menu.BmuStaff.Root"),

            Menu("Menu.Rider.Root", "Rider", "/Rider/Dashboard", "fa-solid fa-motorcycle", 50, true),
            Menu("Menu.Rider.Dashboard", "Dashboard", "/Rider/Dashboard", "fa-solid fa-motorcycle", 10, true, "Rider.Dashboard", "Menu.Rider.Root"),
            Menu("Menu.Rider.Assignments", "Assignments", "/Rider/Assignments", "fa-solid fa-clipboard-list", 20, true, "Rider.Assignments", "Menu.Rider.Root"),
            Menu("Menu.Rider.Pickup", "Pickup", "/Rider/Pickup", "fa-solid fa-barcode", 30, true, "Rider.Pickup", "Menu.Rider.Root"),
            Menu("Menu.Rider.LabHandover", "Lab Handover", "/Rider/LabHandover", "fa-solid fa-truck-medical", 40, true, "Rider.LabHandover", "Menu.Rider.Root"),

            Menu("Menu.LabStaff.Root", "Lab Staff", "/LabStaff/Dashboard", "fa-solid fa-flask", 60, true),
            Menu("Menu.LabStaff.Dashboard", "Dashboard", "/LabStaff/Dashboard", "fa-solid fa-flask", 10, true, "LabStaff.Dashboard", "Menu.LabStaff.Root"),
            Menu("Menu.LabStaff.Receipt", "Receipt", "/LabStaff/Receipt", "fa-solid fa-clipboard-check", 20, true, "LabStaff.Receipt", "Menu.LabStaff.Root"),
            Menu("Menu.LabStaff.Reports", "Reports", "/LabStaff/Reports", "fa-solid fa-file-pdf", 30, true, "LabStaff.Reports", "Menu.LabStaff.Root"),
            Menu("Menu.LabStaff.Notifications", "Notifications", "/LabStaff/Notifications", "fa-solid fa-paper-plane", 40, true, "LabStaff.Notifications", "Menu.LabStaff.Root")
        };

        public static readonly IReadOnlyDictionary<string, string[]> RolePermissionCodes =
            new Dictionary<string, string[]>
            {
                [SystemRoles.Admin] = SystemPermissions.All,
                [SystemRoles.ProjectManager] = new[]
                {
                    SystemPermissions.ProjectManagerDashboardView,
                    SystemPermissions.ProjectManagerAssignmentsView,
                    SystemPermissions.ProjectManagerAssignmentsCreate,
                    SystemPermissions.ProjectManagerAssignmentsUpdate,
                    SystemPermissions.ProjectManagerTargetTimesView,
                    SystemPermissions.ProjectManagerTargetTimesManage,
                    SystemPermissions.ProjectManagerMonitoringView,
                    SystemPermissions.ProjectManagerReportsView,
                    SystemPermissions.ProjectManagerAutoAssignmentsView,
                    SystemPermissions.ProjectManagerAutoAssignmentsManage
                },
                [SystemRoles.BmuAdmin] = new[]
                {
                    SystemPermissions.BmuAdminDashboardView,
                    SystemPermissions.BmuAdminUsersView,
                    SystemPermissions.BmuAdminUsersCreate,
                    SystemPermissions.BmuAdminUsersEdit
                },
                [SystemRoles.BmuStaff] = new[]
                {
                    SystemPermissions.BmuDashboardView,
                    SystemPermissions.BmuSampleRegistrationView,
                    SystemPermissions.BmuSampleRegistrationCreate,
                    SystemPermissions.BmuBarcodeScanCreate,
                    SystemPermissions.BmuStatusView
                },
                [SystemRoles.Rider] = new[]
                {
                    SystemPermissions.RiderDashboardView,
                    SystemPermissions.RiderAssignmentsView,
                    SystemPermissions.RiderPickupStart,
                    SystemPermissions.RiderPickupScan,
                    SystemPermissions.RiderPickupComplete,
                    SystemPermissions.RiderLabArrived,
                    SystemPermissions.RiderStatusView
                },
                [SystemRoles.LabStaff] = new[]
                {
                    SystemPermissions.LaboratoryDashboardView,
                    SystemPermissions.LaboratoryReceiptView,
                    SystemPermissions.LaboratoryReceiptScan,
                    SystemPermissions.LaboratoryReceiptConfirm,
                    SystemPermissions.LaboratoryReportView,
                    SystemPermissions.LaboratoryReportUpload,
                    SystemPermissions.LaboratoryReportFinalize,
                    SystemPermissions.LaboratoryNotificationsSend
                }
            };

        private static PermissionSeedDefinition Permission(
            string code,
            string name,
            string module,
            string description,
            bool isScreenPermission = false)
        {
            return new PermissionSeedDefinition(code, name, module, description, isScreenPermission);
        }

        private static ScreenSeedDefinition Screen(
            string code,
            string name,
            string module,
            string? areaName,
            string? controllerName,
            string? actionName,
            string route,
            string iconCssClass,
            int sortOrder)
        {
            return new ScreenSeedDefinition(
                code,
                name,
                module,
                areaName,
                controllerName,
                actionName,
                route,
                iconCssClass,
                sortOrder);
        }

        private static MenuItemSeedDefinition Menu(
            string code,
            string title,
            string route,
            string iconCssClass,
            int sortOrder,
            bool isVisible,
            string? screenCode = null,
            string? parentCode = null)
        {
            return new MenuItemSeedDefinition(
                code,
                title,
                route,
                iconCssClass,
                sortOrder,
                isVisible,
                screenCode,
                parentCode);
        }
    }
}
