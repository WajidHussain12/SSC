using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class BmuRiderAssignmentHistoryConfiguration : IEntityTypeConfiguration<BmuRiderAssignmentHistory>
    {
        public void Configure(EntityTypeBuilder<BmuRiderAssignmentHistory> builder)
        {
            builder.ToTable("BmuRiderAssignmentHistories");
            EntityConfiguration.ConfigureAppendOnly(builder);
            builder.Property(entity => entity.OldStatus).HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.NewStatus).HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.ActionType).HasConversion<int>();
            builder.Property(entity => entity.Reason).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.Property(entity => entity.PerformedByRole).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.Platform).HasConversion<int>();
            builder.HasIndex(entity => entity.BmuRiderAssignmentId);
            builder.HasIndex(entity => entity.PickupRequestId);
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.OldRiderId);
            builder.HasIndex(entity => entity.NewRiderId);
            builder.HasIndex(entity => entity.ActionType);
            builder.HasIndex(entity => entity.PerformedByUserId);
        }
    }
}
