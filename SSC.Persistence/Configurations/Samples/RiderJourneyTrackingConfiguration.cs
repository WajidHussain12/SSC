using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class RiderJourneyTrackingConfiguration : IEntityTypeConfiguration<RiderJourneyTracking>
{
    public void Configure(EntityTypeBuilder<RiderJourneyTracking> builder)
    {
        builder.ToTable("RiderJourneyTrackings");
        EntityConfiguration.ConfigureAppendOnly(builder);
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Latitude));
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Longitude));
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.RiderJourneyId);
        builder.HasIndex(entity => entity.TrackedAt);
    }
}
}

