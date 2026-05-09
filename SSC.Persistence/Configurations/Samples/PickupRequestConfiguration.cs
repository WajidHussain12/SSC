using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class PickupRequestConfiguration : IEntityTypeConfiguration<PickupRequest>
    {
        public void Configure(EntityTypeBuilder<PickupRequest> builder)
        {
            builder.ToTable("PickupRequests");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.RequestNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.Status).HasConversion<int>();
            builder.Property(entity => entity.CancellationRole).HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.CancellationReason).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.Property(entity => entity.Remarks).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.Property(entity => entity.Platform).HasConversion<int>();
            builder.Property(entity => entity.ClientActionId).HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.IdempotencyKey).HasMaxLength(EntityConfiguration.CodeLength);
            builder.HasIndex(entity => entity.RequestNumber).IsUnique();
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.BmuRiderAssignmentId);
            builder.HasIndex(entity => entity.RequestedByUserId);
            builder.HasIndex(entity => entity.RequestedAt);
            builder.HasIndex(entity => entity.Status);
            builder.HasIndex(entity => entity.AssignedAt);
            builder.HasIndex(entity => entity.PickedUpAt);
            builder.HasIndex(entity => entity.InTransitAt);
            builder.HasIndex(entity => entity.DeliveredAt);
            builder.HasIndex(entity => entity.LabConfirmedAt);
            builder.HasIndex(entity => entity.CancelledAt);
            builder.HasIndex(entity => entity.IsCancelled);
            builder.HasIndex(entity => entity.IsUrgent);
            builder.HasIndex(entity => entity.ClientActionId);
            builder.HasIndex(entity => entity.IdempotencyKey);
        }
    }
}
