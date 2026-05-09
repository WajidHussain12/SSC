using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class RiderJourneyConfiguration : IEntityTypeConfiguration<RiderJourney>
{
    public void Configure(EntityTypeBuilder<RiderJourney> builder)
    {
        builder.ToTable("RiderJourneys");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.Property(entity => entity.TimingStatus).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.BmuRiderAssignmentId).IsUnique();
        builder.HasIndex(entity => entity.RiderId);
        builder.HasIndex(entity => entity.RiderUserId);
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.StartedAt);
        builder.HasIndex(entity => entity.TimingStatus);
    }
}
}
