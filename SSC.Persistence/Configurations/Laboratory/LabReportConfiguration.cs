using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Laboratory
{
internal sealed class LabReportConfiguration : IEntityTypeConfiguration<LabReport>
{
    public void Configure(EntityTypeBuilder<LabReport> builder)
    {
        builder.ToTable("LabReports");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.ReportNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.HasIndex(entity => entity.ReportNumber).IsUnique();
        builder.HasIndex(entity => entity.PatientId);
        builder.HasIndex(entity => entity.SampleTicketId).IsUnique();
        builder.HasIndex(entity => entity.SampleBarcodeId);
        builder.HasIndex(entity => entity.LaboratoryId);
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.MarkedReadyAt);
    }
}
}
