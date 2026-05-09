using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class BmuRiderAssignmentConfiguration : IEntityTypeConfiguration<BmuRiderAssignment>
    {
        public void Configure(EntityTypeBuilder<BmuRiderAssignment> builder)
        {
            builder.ToTable("BmuRiderAssignments");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.AssignmentNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
            builder.Property(entity => entity.Status).HasConversion<int>();
            builder.Property(entity => entity.TimingStatus).HasConversion<int>();
            builder.HasIndex(entity => entity.AssignmentNumber).IsUnique();
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.RiderUserId);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.AssignedAt);
            builder.HasIndex(entity => entity.AssignedByProjectManagerUserId);
            builder.HasIndex(entity => entity.Status);
            builder.HasIndex(entity => entity.IsAutoAssigned);
            builder.HasIndex(entity => entity.AutoAssignmentRuleId);
            builder.HasIndex(entity => entity.DepartedToLabAt);
            builder.HasIndex(entity => entity.ArrivedAtLabAt);
            builder.HasIndex(entity => entity.LabConfirmedAt);
            builder.HasIndex(entity => entity.TargetDeliveryDeadline);
            builder.HasIndex(entity => entity.TimingStatus);
        }
    }
}
