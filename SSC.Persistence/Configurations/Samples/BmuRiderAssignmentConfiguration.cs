using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class BmuRiderAssignmentConfiguration : IEntityTypeConfiguration<BmuRiderAssignment>
    {
        public void Configure(EntityTypeBuilder<BmuRiderAssignment> builder)
        {
            builder.ToTable("BmuRiderAssignments");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.AssignmentNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.Status).HasConversion<int>();
            builder.Property(entity => entity.TimingStatus).HasConversion<int>();
            builder.Property(entity => entity.Platform).HasConversion<int>();
            builder.Property(entity => entity.PickupLatitude).HasPrecision(10, 7);
            builder.Property(entity => entity.PickupLongitude).HasPrecision(10, 7);
            builder.Property(entity => entity.PickupDistanceMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.PickupAllowedRadiusMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.PickupAccuracyMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.DeliveryLatitude).HasPrecision(10, 7);
            builder.Property(entity => entity.DeliveryLongitude).HasPrecision(10, 7);
            builder.Property(entity => entity.DeliveryDistanceMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.DeliveryAllowedRadiusMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.DeliveryAccuracyMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.RouteDistanceMeters).HasPrecision(12, 2);
            builder.HasIndex(entity => entity.AssignmentNumber).IsUnique();
            builder.HasIndex(entity => entity.IsPickupInsideGeofence);
            builder.HasIndex(entity => entity.IsDeliveryInsideGeofence);
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.RiderUserId);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.AssignedAt);
            builder.HasIndex(entity => entity.AssignedByProjectManagerUserId);
            builder.HasIndex(entity => entity.Status);
            builder.HasIndex(entity => entity.IsAutoAssigned);
            builder.HasIndex(entity => entity.AutoAssignmentRuleId);
            builder.HasIndex(entity => entity.DepartedToLabAt);
            builder.HasIndex(entity => entity.ArrivedAtLabAt);
            builder.HasIndex(entity => entity.LabConfirmedAt);
            builder.HasIndex(entity => entity.TargetDeliveryDeadline);
            builder.HasIndex(entity => entity.TimingStatus);
        }
    }
}
