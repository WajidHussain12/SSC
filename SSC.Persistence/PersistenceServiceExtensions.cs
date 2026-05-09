using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SSC.Application.Interfaces.Context;
using SSC.Application.Interfaces.Admin;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.Interfaces.BmuAdmin;
using SSC.Application.Interfaces.Files;
using SSC.Application.Interfaces.Geofencing;
using SSC.Application.Interfaces.Seeding;
using SSC.Application.Interfaces.Identity;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.Interfaces.Navigation;
using SSC.Application.Interfaces.Notifications;
using SSC.Application.Interfaces.Offline;
using SSC.Application.Interfaces.ProjectManager;
using SSC.Application.Interfaces.Reporting;
using SSC.Application.Interfaces.Rider;
using SSC.Application.Interfaces.Security;
using SSC.Persistence.Context;
using SSC.Persistence.IdentityModels;
using SSC.Persistence.Options;
using SSC.Persistence.Seeding;
using SSC.Persistence.Services.Admin;
using SSC.Persistence.Services.Auth;
using SSC.Persistence.Services.Bmu;
using SSC.Persistence.Services.BmuAdmin;
using SSC.Persistence.Services.Files;
using SSC.Persistence.Services.Geofencing;
using SSC.Persistence.Services.Laboratory;
using SSC.Persistence.Services.Navigation;
using SSC.Persistence.Services.Notifications;
using SSC.Persistence.Services.Offline;
using SSC.Persistence.Services.ProjectManager;
using SSC.Persistence.Services.Reporting;
using SSC.Persistence.Services.Rider;
using SSC.Persistence.Services.Security;

namespace SSC.Persistence
{
    public static class PersistenceServiceExtensions
    {
        public static IServiceCollection AddPersistence(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SSC_ConnectionString");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'SSC_ConnectionString' is not configured.");
            }

            if (connectionString.Contains('[', StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Connection string 'SSC_ConnectionString' still contains placeholders. Configure it with user secrets or environment variables.");
            }

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySql(
                    connectionString,
                    new MySqlServerVersion(new Version(8, 0, 0)),
                    mySqlOptions =>
                    {
                        mySqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    });
            });

            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());
            services.Configure<SeedSettings>(
                configuration.GetSection(SeedSettings.SectionName));
            services.Configure<FileStorageSettings>(
                configuration.GetSection(FileStorageSettings.SectionName));
            services.Configure<NotificationSettings>(
                configuration.GetSection(NotificationSettings.SectionName));
            services.Configure<ReportExportSettings>(
                configuration.GetSection(ReportExportSettings.SectionName));
            services.Configure<GoogleMapsOptions>(
                configuration.GetSection(GoogleMapsOptions.SectionName));
            services.Configure<GeoFencingOptions>(
                configuration.GetSection(GeoFencingOptions.SectionName));
            services.Configure<WorkflowAutomationOptions>(
                configuration.GetSection(WorkflowAutomationOptions.SectionName));
            services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IReportFileService, ReportFileService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddHttpClient<ISmsService, SmsProviderService>();
            services.AddHttpClient<IWhatsAppService, WhatsAppProviderService>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<INavigationMenuService, NavigationMenuService>();
            services.AddScoped<IAdminAccessService, AdminAccessService>();
            services.AddScoped<IAdminMasterService, AdminMasterService>();
            services.AddScoped<IAdminUserService, AdminUserService>();
            services.AddScoped<IBmuAdminUserService, BmuAdminUserService>();
            services.AddScoped<IBmuSampleRegistrationService, BmuSampleRegistrationService>();
            services.AddScoped<IPickupRequestService, PickupRequestService>();
            services.AddScoped<IProjectManagerAssignmentService, ProjectManagerAssignmentService>();
            services.AddScoped<IRiderPickupService, RiderPickupService>();
            services.AddScoped<ILaboratoryReceiptService, LaboratoryReceiptService>();
            services.AddScoped<ILabReportService, LabReportService>();
            services.AddScoped<IReportingDashboardService, ReportingDashboardService>();
            services.AddScoped<IGeoDistanceService, GeoDistanceService>();
            services.AddScoped<IGeoFenceValidationService, GeoFenceValidationService>();
            services.AddScoped<IGeoFenceManagementService, GeoFenceManagementService>();
            services.AddScoped<IRouteDistanceService, RouteDistanceService>();
            services.AddScoped<IOfflineSyncService, OfflineSyncService>();

            services
                .AddIdentityCore<ApplicationUser>(ConfigureIdentityOptions)
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            return services;
        }

        private static void ConfigureIdentityOptions(IdentityOptions options)
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
        }
    }
}
