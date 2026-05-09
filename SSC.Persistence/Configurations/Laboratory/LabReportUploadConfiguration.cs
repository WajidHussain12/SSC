using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LabReportUploadConfiguration : IEntityTypeConfiguration<LabReportUpload>
{
    public void Configure(EntityTypeBuilder<LabReportUpload> builder)
    {
        builder.ToTable("LabReportUploads");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.FileStorageType).HasConversion<int>();
        builder.Property(entity => entity.UploadSource).HasConversion<int>();
        builder.Property(entity => entity.FileName).IsRequired().HasMaxLength(255);
        builder.Property(entity => entity.OriginalFileName).IsRequired().HasMaxLength(255);
        builder.Property(entity => entity.FilePath).IsRequired().HasMaxLength(EntityConfiguration.PathLength);
        builder.Property(entity => entity.ContentType).IsRequired().HasMaxLength(100);
        builder.Property(entity => entity.ReplacementReason).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.LabReportId);
        builder.HasIndex(entity => entity.UploadedByUserId);
        builder.HasIndex(entity => entity.UploadedAt);
        builder.HasIndex(entity => entity.IsFinal);
    }
}
}
