namespace SSC.Domain.Constants
{
    public static class SystemPermissions
    {
        public const string AdminDashboardView = "Admin.Dashboard.View";
        public const string AdminUsersView = "Admin.Users.View";
        public const string AdminUsersCreate = "Admin.Users.Create";
        public const string AdminUsersEdit = "Admin.Users.Edit";
        public const string AdminRolesView = "Admin.Roles.View";
        public const string AdminRolesManage = "Admin.Roles.Manage";
        public const string AdminPermissionsManage = "Admin.Permissions.Manage";
        public const string AdminBmusView = "Admin.Bmus.View";
        public const string AdminBmusCreate = "Admin.Bmus.Create";
        public const string AdminBmusEdit = "Admin.Bmus.Edit";
        public const string AdminRidersView = "Admin.Riders.View";
        public const string AdminRidersCreate = "Admin.Riders.Create";
        public const string AdminRidersEdit = "Admin.Riders.Edit";
        public const string AdminLaboratoriesView = "Admin.Laboratories.View";
        public const string AdminLaboratoriesCreate = "Admin.Laboratories.Create";
        public const string AdminLaboratoriesEdit = "Admin.Laboratories.Edit";
        public const string AdminReportsView = "Admin.Reports.View";
        public const string AdminAnalyticsView = "Admin.Analytics.View";
        public const string AdminSettingsManage = "Admin.Settings.Manage";

        public const string ProjectManagerDashboardView = "ProjectManager.Dashboard.View";
        public const string ProjectManagerAssignmentsView = "ProjectManager.Assignments.View";
        public const string ProjectManagerAssignmentsCreate = "ProjectManager.Assignments.Create";
        public const string ProjectManagerAssignmentsUpdate = "ProjectManager.Assignments.Update";
        public const string ProjectManagerTargetTimesView = "ProjectManager.TargetTimes.View";
        public const string ProjectManagerTargetTimesManage = "ProjectManager.TargetTimes.Manage";
        public const string ProjectManagerMonitoringView = "ProjectManager.Monitoring.View";
        public const string ProjectManagerReportsView = "ProjectManager.Reports.View";
        public const string ProjectManagerAutoAssignmentsView = "ProjectManager.AutoAssignments.View";
        public const string ProjectManagerAutoAssignmentsManage = "ProjectManager.AutoAssignments.Manage";

        public const string BmuAdminDashboardView = "BmuAdmin.Dashboard.View";
        public const string BmuAdminUsersView = "BmuAdmin.Users.View";
        public const string BmuAdminUsersCreate = "BmuAdmin.Users.Create";
        public const string BmuAdminUsersEdit = "BmuAdmin.Users.Edit";

        public const string BmuDashboardView = "Bmu.Dashboard.View";
        public const string BmuSampleRegistrationView = "Bmu.SampleRegistration.View";
        public const string BmuSampleRegistrationCreate = "Bmu.SampleRegistration.Create";
        public const string BmuBarcodeScanCreate = "Bmu.BarcodeScan.Create";
        public const string BmuStatusView = "Bmu.Status.View";

        public const string RiderDashboardView = "Rider.Dashboard.View";
        public const string RiderAssignmentsView = "Rider.Assignments.View";
        public const string RiderPickupStart = "Rider.Pickup.Start";
        public const string RiderPickupScan = "Rider.Pickup.Scan";
        public const string RiderPickupComplete = "Rider.Pickup.Complete";
        public const string RiderLabArrived = "Rider.Lab.Arrived";
        public const string RiderStatusView = "Rider.Status.View";

        public const string LaboratoryDashboardView = "Laboratory.Dashboard.View";
        public const string LaboratoryReceiptView = "Laboratory.Receipt.View";
        public const string LaboratoryReceiptScan = "Laboratory.Receipt.Scan";
        public const string LaboratoryReceiptConfirm = "Laboratory.Receipt.Confirm";
        public const string LaboratoryReportView = "Laboratory.Report.View";
        public const string LaboratoryReportUpload = "Laboratory.Report.Upload";
        public const string LaboratoryReportFinalize = "Laboratory.Report.Finalize";
        public const string LaboratoryNotificationsSend = "Laboratory.Notifications.Send";

        public static readonly string[] All =
        {
            AdminDashboardView,
            AdminUsersView,
            AdminUsersCreate,
            AdminUsersEdit,
            AdminRolesView,
            AdminRolesManage,
            AdminPermissionsManage,
            AdminBmusView,
            AdminBmusCreate,
            AdminBmusEdit,
            AdminRidersView,
            AdminRidersCreate,
            AdminRidersEdit,
            AdminLaboratoriesView,
            AdminLaboratoriesCreate,
            AdminLaboratoriesEdit,
            AdminReportsView,
            AdminAnalyticsView,
            AdminSettingsManage,
            ProjectManagerDashboardView,
            ProjectManagerAssignmentsView,
            ProjectManagerAssignmentsCreate,
            ProjectManagerAssignmentsUpdate,
            ProjectManagerTargetTimesView,
            ProjectManagerTargetTimesManage,
            ProjectManagerMonitoringView,
            ProjectManagerReportsView,
            ProjectManagerAutoAssignmentsView,
            ProjectManagerAutoAssignmentsManage,
            BmuAdminDashboardView,
            BmuAdminUsersView,
            BmuAdminUsersCreate,
            BmuAdminUsersEdit,
            BmuDashboardView,
            BmuSampleRegistrationView,
            BmuSampleRegistrationCreate,
            BmuBarcodeScanCreate,
            BmuStatusView,
            RiderDashboardView,
            RiderAssignmentsView,
            RiderPickupStart,
            RiderPickupScan,
            RiderPickupComplete,
            RiderLabArrived,
            RiderStatusView,
            LaboratoryDashboardView,
            LaboratoryReceiptView,
            LaboratoryReceiptScan,
            LaboratoryReceiptConfirm,
            LaboratoryReportView,
            LaboratoryReportUpload,
            LaboratoryReportFinalize,
            LaboratoryNotificationsSend
        };
    }
}
