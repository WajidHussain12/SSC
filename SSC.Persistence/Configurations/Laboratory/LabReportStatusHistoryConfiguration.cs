using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LabReportStatusHistoryConfiguration : IEntityTypeConfiguration<LabReportStatusHistory>
{
    public void Configure(EntityTypeBuilder<LabReportStatusHistory> builder)
    {
        builder.ToTable("LabReportStatusHistories");
        EntityConfiguration.ConfigureAppendOnly(builder);
        builder.Property(entity => entity.OldStatus).HasConversion<int>();
        builder.Property(entity => entity.NewStatus).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.LabReportId);
        builder.HasIndex(entity => entity.NewStatus);
        builder.HasIndex(entity => entity.ChangedAt);
    }
}
}

