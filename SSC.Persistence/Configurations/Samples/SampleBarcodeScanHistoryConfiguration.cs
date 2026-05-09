using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class SampleBarcodeScanHistoryConfiguration
        : IEntityTypeConfiguration<SampleBarcodeScanHistory>
    {
        public void Configure(EntityTypeBuilder<SampleBarcodeScanHistory> builder)
        {
            builder.ToTable("SampleBarcodeScanHistories");
            EntityConfiguration.ConfigureAppendOnly(builder);
            builder.Property(entity => entity.BarcodeValue).IsRequired().HasMaxLength(128);
            builder.Property(entity => entity.CNNumber).IsRequired().HasMaxLength(128);
            builder.Property(entity => entity.ScanStage).HasConversion<int>();
            builder.Property(entity => entity.ScanSource).HasConversion<int>();
            builder.Property(entity => entity.ScanResult).HasConversion<int>();
            builder.Property(entity => entity.DeviceIdentifier).HasMaxLength(150);
            builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.HasIndex(entity => new { entity.SampleBarcodeId, entity.ScanStage }).IsUnique();
            builder.HasIndex(entity => entity.SampleTicketId);
            builder.HasIndex(entity => entity.BarcodeValue);
            builder.HasIndex(entity => entity.CNNumber);
            builder.HasIndex(entity => entity.ScannedByUserId);
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.ScannedAt);
            builder.HasIndex(entity => entity.ScanStage);
            builder.HasIndex(entity => entity.ScanResult);
        }
    }
}
