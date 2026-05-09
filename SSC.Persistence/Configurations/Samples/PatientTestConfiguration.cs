using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class PatientTestConfiguration : IEntityTypeConfiguration<PatientTest>
{
    public void Configure(EntityTypeBuilder<PatientTest> builder)
    {
        builder.ToTable("PatientTests");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.ReportStatus).HasConversion<int>();
        builder.HasIndex(entity => entity.PatientId);
        builder.HasIndex(entity => entity.SampleTicketId);
        builder.HasIndex(entity => entity.MedicalTestId);
        builder.HasIndex(entity => new { entity.SampleTicketId, entity.MedicalTestId }).IsUnique();
    }
}
}
