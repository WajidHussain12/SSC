using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class RiderBmuAutoAssignmentRuleConfiguration
        : IEntityTypeConfiguration<RiderBmuAutoAssignmentRule>
    {
        public void Configure(EntityTypeBuilder<RiderBmuAutoAssignmentRule> builder)
        {
            builder.ToTable("RiderBmuAutoAssignmentRules");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.HasIndex(entity => new { entity.RiderId, entity.BmuId }).IsUnique();
            builder.HasIndex(entity => entity.RiderId);
            builder.HasIndex(entity => entity.RiderUserId);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.Priority);
        }
    }
}
