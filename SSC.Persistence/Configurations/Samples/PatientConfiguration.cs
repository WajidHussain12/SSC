using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.FullName).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Cnic).HasMaxLength(20);
        builder.Property(entity => entity.ContactNumber).IsRequired().HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.WhatsAppNumber).HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.Address).HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.ExternalReference).HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Gender).HasConversion<int>();
        builder.HasIndex(entity => entity.ContactNumber);
        builder.HasIndex(entity => entity.Cnic);
        builder.HasIndex(entity => entity.ExternalReference).IsUnique();
        builder.HasIndex(entity => entity.RegisteredAt);
        builder.HasIndex(entity => entity.RegisteredByUserId);
        builder.HasIndex(entity => entity.CityId);
        builder.HasIndex(entity => entity.AreaId);
    }
}
}
