using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class SampleCollectionConfirmationConfiguration : IEntityTypeConfiguration<SampleCollectionConfirmation>
{
    public void Configure(EntityTypeBuilder<SampleCollectionConfirmation> builder)
    {
        builder.ToTable("SampleCollectionConfirmations");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.SampleTicketId).IsUnique();
        builder.HasIndex(entity => entity.ConfirmedByUserId);
        builder.HasIndex(entity => entity.ConfirmedAt);
    }
}
}
