using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Samples
{
internal sealed class MedicalTestConfiguration : IEntityTypeConfiguration<MedicalTest>
{
    public void Configure(EntityTypeBuilder<MedicalTest> builder)
    {
        builder.ToTable("MedicalTests");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Code).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Description).HasMaxLength(EntityConfiguration.AddressLength);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasIndex(entity => entity.Name);
    }
}
}
