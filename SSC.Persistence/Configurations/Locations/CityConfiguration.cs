using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Code).HasMaxLength(EntityConfiguration.CodeLength);
        builder.HasIndex(entity => entity.Name);
        builder.HasIndex(entity => entity.Code).IsUnique();
    }
}
}
