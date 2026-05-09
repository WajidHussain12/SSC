using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("Areas");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Code).HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.PostalCode).HasMaxLength(20);
        builder.HasIndex(entity => entity.CityId);
        builder.HasIndex(entity => new { entity.CityId, entity.Name });
    }
}
}
