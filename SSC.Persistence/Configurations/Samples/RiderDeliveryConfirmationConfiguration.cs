using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class RiderDeliveryConfirmationConfiguration : IEntityTypeConfiguration<RiderDeliveryConfirmation>
{
    public void Configure(EntityTypeBuilder<RiderDeliveryConfirmation> builder)
    {
        builder.ToTable("RiderDeliveryConfirmations");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.LabRepresentativeName).HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.BmuRiderAssignmentId).IsUnique();
        builder.HasIndex(entity => entity.RiderJourneyId);
        builder.HasIndex(entity => entity.RiderId);
        builder.HasIndex(entity => entity.DeliveredAt);
    }
}
}
