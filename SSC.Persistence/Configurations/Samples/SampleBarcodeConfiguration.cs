using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class SampleBarcodeConfiguration : IEntityTypeConfiguration<SampleBarcode>
    {
        public void Configure(EntityTypeBuilder<SampleBarcode> builder)
        {
            builder.ToTable("SampleBarcodes");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.BarcodeValue).IsRequired().HasMaxLength(128);
            builder.Property(entity => entity.CNNumber).IsRequired().HasMaxLength(128);
            builder.Property(entity => entity.BarcodeStatus).HasConversion<int>();
            builder.Property(entity => entity.CurrentSampleStatus).HasConversion<int>();
            builder.HasIndex(entity => entity.BarcodeValue).IsUnique();
            builder.HasIndex(entity => entity.CNNumber).IsUnique();
            builder.HasIndex(entity => entity.SampleTicketId);
            builder.HasIndex(entity => entity.PatientId);
            builder.HasIndex(entity => entity.SampleBottleId);
            builder.HasIndex(entity => entity.BarcodeStatus);
            builder.HasIndex(entity => entity.CurrentSampleStatus);
            builder.HasIndex(entity => entity.UsedByBmuUserId);
            builder.HasIndex(entity => entity.UsedAt);
        }
    }
}
