using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class TargetDeliveryTimeConfiguration : IEntityTypeConfiguration<TargetDeliveryTime>
{
    public void Configure(EntityTypeBuilder<TargetDeliveryTime> builder)
    {
        builder.ToTable("TargetDeliveryTimes");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.HasIndex(entity => entity.BmuId);
        builder.HasIndex(entity => entity.LaboratoryId);
        builder.HasIndex(entity => entity.EffectiveFrom);
    }
}
}
