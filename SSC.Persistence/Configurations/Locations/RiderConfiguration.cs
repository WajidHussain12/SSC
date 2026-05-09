using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class RiderConfiguration : IEntityTypeConfiguration<Rider>
{
    public void Configure(EntityTypeBuilder<Rider> builder)
    {
        builder.ToTable("Riders");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.RiderType).HasConversion<int>();
        builder.Property(entity => entity.FullName).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.ContactNumber).IsRequired().HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.WhatsAppNumber).HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.Address).HasMaxLength(EntityConfiguration.AddressLength);
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Latitude));
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Longitude));
        builder.HasIndex(entity => entity.RiderUserId).IsUnique();
        builder.HasIndex(entity => entity.RiderType);
        builder.HasIndex(entity => entity.CityId);
        builder.HasIndex(entity => entity.AreaId);
    }
}
}
