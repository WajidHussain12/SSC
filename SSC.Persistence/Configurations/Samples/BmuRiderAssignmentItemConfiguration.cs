using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class BmuRiderAssignmentItemConfiguration
        : IEntityTypeConfiguration<BmuRiderAssignmentItem>
    {
        public void Configure(EntityTypeBuilder<BmuRiderAssignmentItem> builder)
        {
            builder.ToTable("BmuRiderAssignmentItems");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.Status).HasConversion<int>();
            builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.HasIndex(entity => entity.BmuRiderAssignmentId);
            builder.HasIndex(entity => entity.SampleTicketId);
            builder.HasIndex(entity => entity.SampleBarcodeId);
            builder.HasIndex(entity => new { entity.BmuRiderAssignmentId, entity.SampleBarcodeId }).IsUnique();
            builder.HasIndex(entity => entity.Status);
            builder.HasIndex(entity => entity.PickupScannedAt);
            builder.HasIndex(entity => entity.LabReceivedAt);
        }
    }
}
