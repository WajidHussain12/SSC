using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class SampleBottleConfiguration : IEntityTypeConfiguration<SampleBottle>
{
    public void Configure(EntityTypeBuilder<SampleBottle> builder)
    {
        builder.ToTable("SampleBottles");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.CollectionStatus).HasConversion<int>();
        builder.HasIndex(entity => entity.SampleTicketId);
        builder.HasIndex(entity => entity.MedicalTestId);
        builder.HasIndex(entity => entity.BottleNumber);
    }
}
}
