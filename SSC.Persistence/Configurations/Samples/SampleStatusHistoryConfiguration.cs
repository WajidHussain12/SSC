using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class SampleStatusHistoryConfiguration : IEntityTypeConfiguration<SampleStatusHistory>
{
    public void Configure(EntityTypeBuilder<SampleStatusHistory> builder)
    {
        builder.ToTable("SampleStatusHistories");
        EntityConfiguration.ConfigureAppendOnly(builder);
        builder.Property(entity => entity.OldStatus).HasConversion<int>();
        builder.Property(entity => entity.NewStatus).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.SampleTicketId);
        builder.HasIndex(entity => entity.NewStatus);
        builder.HasIndex(entity => entity.ChangedAt);
    }
}
}

