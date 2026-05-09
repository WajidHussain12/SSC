using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SSC.Application.Interfaces.Context;
using SSC.Domain.Common;
using SSC.Domain.Entities;
using SSC.Persistence.IdentityModels;

namespace SSC.Persistence.Context
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Area> Areas => Set<Area>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Bmu> Bmus => Set<Bmu>();
        public DbSet<BmuRiderAssignmentHistory> BmuRiderAssignmentHistories => Set<BmuRiderAssignmentHistory>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<GeoFenceLocation> GeoFenceLocations => Set<GeoFenceLocation>();
        public DbSet<Laboratory> Laboratories => Set<Laboratory>();
        public DbSet<LaboratorySampleReceiving> LaboratorySampleReceivings => Set<LaboratorySampleReceiving>();
        public DbSet<LaboratorySampleReceivingItem> LaboratorySampleReceivingItems => Set<LaboratorySampleReceivingItem>();
        public DbSet<LabReport> LabReports => Set<LabReport>();
        public DbSet<LabReportStatusHistory> LabReportStatusHistories => Set<LabReportStatusHistory>();
        public DbSet<LabReportTest> LabReportTests => Set<LabReportTest>();
        public DbSet<LabReportUpload> LabReportUploads => Set<LabReportUpload>();
        public DbSet<LocationRoute> LocationRoutes => Set<LocationRoute>();
        public DbSet<MedicalTest> MedicalTests => Set<MedicalTest>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
        public DbSet<OfflineActionQueue> OfflineActionQueues => Set<OfflineActionQueue>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<PatientTest> PatientTests => Set<PatientTest>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<PickupRequest> PickupRequests => Set<PickupRequest>();
        public DbSet<BmuRiderAssignment> BmuRiderAssignments => Set<BmuRiderAssignment>();
        public DbSet<BmuRiderAssignmentItem> BmuRiderAssignmentItems => Set<BmuRiderAssignmentItem>();
        public DbSet<Rider> Riders => Set<Rider>();
        public DbSet<RiderDeliveryConfirmation> RiderDeliveryConfirmations => Set<RiderDeliveryConfirmation>();
        public DbSet<RiderJourney> RiderJourneys => Set<RiderJourney>();
        public DbSet<RiderJourneyTracking> RiderJourneyTrackings => Set<RiderJourneyTracking>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<SampleBottle> SampleBottles => Set<SampleBottle>();
        public DbSet<SampleIssueFeedback> SampleIssueFeedbacks => Set<SampleIssueFeedback>();
        public DbSet<SampleCollectionConfirmation> SampleCollectionConfirmations => Set<SampleCollectionConfirmation>();
        public DbSet<RiderBmuAutoAssignmentRule> RiderBmuAutoAssignmentRules => Set<RiderBmuAutoAssignmentRule>();
        public DbSet<SampleBarcode> SampleBarcodes => Set<SampleBarcode>();
        public DbSet<SampleBarcodeScanHistory> SampleBarcodeScanHistories => Set<SampleBarcodeScanHistory>();
        public DbSet<SampleStatusHistory> SampleStatusHistories => Set<SampleStatusHistory>();
        public DbSet<SampleTicket> SampleTickets => Set<SampleTicket>();
        public DbSet<Screen> Screens => Set<Screen>();
        public DbSet<SmsNotificationLog> SmsNotificationLogs => Set<SmsNotificationLog>();
        public DbSet<TargetDeliveryTime> TargetDeliveryTimes => Set<TargetDeliveryTime>();
        public DbSet<TaskGeoFenceLog> TaskGeoFenceLogs => Set<TaskGeoFenceLog>();
        public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<WhatsAppNotificationLog> WhatsAppNotificationLogs => Set<WhatsAppNotificationLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<ApplicationRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            ConfigureRestrictDeletes(builder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAppendOnlyFields();
            ApplyAuditFields();

            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAppendOnlyFields()
        {
            var utcNow = DateTimeOffset.UtcNow;

            foreach (var entry in ChangeTracker.Entries<AppendOnlyEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = entry.Entity.CreatedAt == default
                        ? utcNow
                        : entry.Entity.CreatedAt;

                    continue;
                }

                if (entry.State is EntityState.Modified or EntityState.Deleted)
                {
                    throw new InvalidOperationException(
                        $"{entry.Metadata.ClrType.Name} is append-only and cannot be modified or deleted.");
                }
            }
        }

        private void ApplyAuditFields()
        {
            var utcNow = DateTimeOffset.UtcNow;

            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = entry.Entity.CreatedAt == default
                        ? utcNow
                        : entry.Entity.CreatedAt;
                    entry.Entity.IsActive = true;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = utcNow;
                }

                if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.IsActive = false;
                    entry.Entity.DeletedAt = utcNow;
                    entry.Entity.UpdatedAt = utcNow;
                }
            }
        }

        private static void ConfigureRestrictDeletes(ModelBuilder builder)
        {
            foreach (var foreignKey in builder.Model
                         .GetEntityTypes()
                         .SelectMany(entityType => entityType.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
