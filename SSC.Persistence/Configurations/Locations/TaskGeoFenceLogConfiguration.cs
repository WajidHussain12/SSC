using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
    internal sealed class TaskGeoFenceLogConfiguration : IEntityTypeConfiguration<TaskGeoFenceLog>
    {
        public void Configure(EntityTypeBuilder<TaskGeoFenceLog> builder)
        {
            builder.ToTable("TaskGeoFenceLogs");
            EntityConfiguration.ConfigureAppendOnly(builder);
            builder.Property(entity => entity.EventType).HasConversion<int>();
            builder.Property(entity => entity.TargetEntityType).HasConversion<int>();
            builder.Property(entity => entity.Platform).HasConversion<int>();
            builder.Property(entity => entity.RiderLatitude).HasPrecision(10, 7);
            builder.Property(entity => entity.RiderLongitude).HasPrecision(10, 7);
            builder.Property(entity => entity.TargetLatitude).HasPrecision(10, 7);
            builder.Property(entity => entity.TargetLongitude).HasPrecision(10, 7);
            builder.Property(entity => entity.DistanceMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.AllowedRadiusMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.AccuracyMeters).HasPrecision(12, 2);
            builder.Property(entity => entity.ValidationMessage).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.HasIndex(entity => entity.PickupRequestId);
            builder.HasIndex(entity => entity.BmuRiderAssignmentId);
            builder.HasIndex(entity => entity.SampleTicketId);
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.EventType);
            builder.HasIndex(entity => entity.TargetEntityType);
            builder.HasIndex(entity => entity.TargetEntityId);
            builder.HasIndex(entity => entity.CapturedAt);
            builder.HasIndex(entity => entity.ServerReceivedAt);
            builder.HasIndex(entity => entity.IsInsideGeofence);
        }
    }
}
