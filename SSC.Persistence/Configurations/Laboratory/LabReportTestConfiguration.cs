using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LabReportTestConfiguration : IEntityTypeConfiguration<LabReportTest>
{
    public void Configure(EntityTypeBuilder<LabReportTest> builder)
    {
        builder.ToTable("LabReportTests");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.HasIndex(entity => entity.LabReportId);
        builder.HasIndex(entity => entity.PatientTestId);
        builder.HasIndex(entity => entity.MedicalTestId);
        builder.HasIndex(entity => new { entity.LabReportId, entity.MedicalTestId }).IsUnique();
    }
}
}
