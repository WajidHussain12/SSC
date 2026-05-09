using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Offline
{
    internal sealed class OfflineActionQueueConfiguration : IEntityTypeConfiguration<OfflineActionQueue>
    {
        public void Configure(EntityTypeBuilder<OfflineActionQueue> builder)
        {
            builder.ToTable("OfflineActionQueue");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.ClientActionId).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.IdempotencyKey).HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.Role).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.Platform).HasConversion<int>();
            builder.Property(entity => entity.DeviceId).HasMaxLength(150);
            builder.Property(entity => entity.ActionType).HasConversion<int>();
            builder.Property(entity => entity.EntityType).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.PayloadJson).HasColumnType("longtext");
            builder.Property(entity => entity.Status).HasConversion<int>();
            builder.Property(entity => entity.LastError).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.Property(entity => entity.ConflictReason).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.HasIndex(entity => entity.ClientActionId).IsUnique();
            builder.HasIndex(entity => entity.IdempotencyKey);
            builder.HasIndex(entity => entity.UserId);
            builder.HasIndex(entity => entity.Platform);
            builder.HasIndex(entity => entity.ActionType);
            builder.HasIndex(entity => entity.EntityType);
            builder.HasIndex(entity => entity.EntityId);
            builder.HasIndex(entity => new { entity.Status, entity.CreatedAt });
            builder.HasIndex(entity => entity.ServerReceivedAt);
        }
    }
}
