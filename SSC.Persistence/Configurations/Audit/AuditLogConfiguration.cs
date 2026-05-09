using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Audit
{
internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        EntityConfiguration.ConfigureAppendOnly(builder);
        builder.Property(entity => entity.EntityName).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.ActionType).HasConversion<int>();
        builder.Property(entity => entity.OldValues).HasColumnType("longtext");
        builder.Property(entity => entity.NewValues).HasColumnType("longtext");
        builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
        builder.Property(entity => entity.IpAddress).HasMaxLength(64);
        builder.HasIndex(entity => entity.EntityName);
        builder.HasIndex(entity => entity.EntityId);
        builder.HasIndex(entity => entity.ActionType);
        builder.HasIndex(entity => entity.UserId);
        builder.HasIndex(entity => entity.OccurredAt);
    }
}
}

