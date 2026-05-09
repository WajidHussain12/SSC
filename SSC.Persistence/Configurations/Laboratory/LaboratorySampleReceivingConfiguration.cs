using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LaboratorySampleReceivingConfiguration : IEntityTypeConfiguration<LaboratorySampleReceiving>
{
    public void Configure(EntityTypeBuilder<LaboratorySampleReceiving> builder)
    {
        builder.ToTable("LaboratorySampleReceivings");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.ReceivingNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.HasIndex(entity => entity.ReceivingNumber).IsUnique();
        builder.HasIndex(entity => entity.LaboratoryId);
        builder.HasIndex(entity => entity.BmuRiderAssignmentId);
        builder.HasIndex(entity => entity.RiderId);
        builder.HasIndex(entity => entity.ReceivedByUserId);
        builder.HasIndex(entity => entity.ReceivedAt);
        builder.HasIndex(entity => entity.Status);
    }
}
}
