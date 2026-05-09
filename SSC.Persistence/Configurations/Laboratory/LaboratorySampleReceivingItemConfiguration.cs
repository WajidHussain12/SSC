using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LaboratorySampleReceivingItemConfiguration : IEntityTypeConfiguration<LaboratorySampleReceivingItem>
{
    public void Configure(EntityTypeBuilder<LaboratorySampleReceivingItem> builder)
    {
        builder.ToTable("LaboratorySampleReceivingItems");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.BarcodeValue).IsRequired().HasMaxLength(128);
        builder.Property(entity => entity.CNNumber).IsRequired().HasMaxLength(128);
        builder.Property(entity => entity.Condition).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.LaboratorySampleReceivingId);
        builder.HasIndex(entity => entity.SampleTicketId);
        builder.HasIndex(entity => entity.SampleBarcodeId);
        builder.HasIndex(entity => new { entity.LaboratorySampleReceivingId, entity.SampleBarcodeId }).IsUnique();
        builder.HasIndex(entity => entity.BarcodeValue);
        builder.HasIndex(entity => entity.CNNumber);
        builder.HasIndex(entity => entity.Condition);
        builder.HasIndex(entity => entity.ReceivedAt);
        builder.HasIndex(entity => entity.ReceivedByUserId);
    }
}
}
