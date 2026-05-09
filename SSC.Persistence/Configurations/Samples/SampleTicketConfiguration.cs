using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class SampleTicketConfiguration : IEntityTypeConfiguration<SampleTicket>
{
    public void Configure(EntityTypeBuilder<SampleTicket> builder)
    {
        builder.ToTable("SampleTickets");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.TicketNumber).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.Property(entity => entity.CollectionStatus).HasConversion<int>();
        builder.HasIndex(entity => entity.TicketNumber).IsUnique();
        builder.HasIndex(entity => entity.PatientId);
        builder.HasIndex(entity => entity.BmuId);
        builder.HasIndex(entity => entity.LaboratoryId);
        builder.HasIndex(entity => entity.BmuUserId);
        builder.HasIndex(entity => entity.RegistrationTime);
        builder.HasIndex(entity => entity.Status);
    }
}
}
