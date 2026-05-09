using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
    internal sealed class GeoFenceLocationConfiguration : IEntityTypeConfiguration<GeoFenceLocation>
    {
        public void Configure(EntityTypeBuilder<GeoFenceLocation> builder)
        {
            builder.ToTable("GeoFenceLocations");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.EntityType).HasConversion<int>();
            builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.Latitude).HasPrecision(10, 7);
            builder.Property(entity => entity.Longitude).HasPrecision(10, 7);
            builder.Property(entity => entity.RadiusMeters).HasPrecision(12, 2);
            builder.HasIndex(entity => new { entity.EntityType, entity.EntityId, entity.IsActive });
        }
    }
}
