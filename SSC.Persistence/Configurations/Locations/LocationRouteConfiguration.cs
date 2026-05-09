using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class LocationRouteConfiguration : IEntityTypeConfiguration<LocationRoute>
{
    public void Configure(EntityTypeBuilder<LocationRoute> builder)
    {
        builder.ToTable("LocationRoutes");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.FromAddress).IsRequired().HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.ToAddress).IsRequired().HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.DistanceInKilometers).HasPrecision(8, 2);
        builder.HasIndex(entity => entity.BmuId);
        builder.HasIndex(entity => entity.LaboratoryId);
    }
}
}
