using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
    internal sealed class SampleIssueFeedbackConfiguration : IEntityTypeConfiguration<SampleIssueFeedback>
    {
        public void Configure(EntityTypeBuilder<SampleIssueFeedback> builder)
        {
            builder.ToTable("SampleIssueFeedbacks");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.IssueType).HasConversion<int>();
            builder.Property(entity => entity.Remarks).IsRequired().HasMaxLength(EntityConfiguration.RemarksLength);
            builder.Property(entity => entity.ResolutionRemarks).HasMaxLength(EntityConfiguration.RemarksLength);
            builder.HasIndex(entity => entity.SampleTicketId);
            builder.HasIndex(entity => entity.SampleBarcodeId);
            builder.HasIndex(entity => entity.LaboratorySampleReceivingItemId);
            builder.HasIndex(entity => entity.IssueType);
            builder.HasIndex(entity => entity.ReportedByUserId);
            builder.HasIndex(entity => entity.ReportedAt);
            builder.HasIndex(entity => entity.IsResolved);
        }
    }
}
