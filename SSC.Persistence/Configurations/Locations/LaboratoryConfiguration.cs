using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;
using LaboratoryEntity = SSC.Domain.Entities.Laboratory;

namespace SSC.Persistence.Configurations.Locations
{
internal sealed class LaboratoryConfiguration : IEntityTypeConfiguration<LaboratoryEntity>
{
    public void Configure(EntityTypeBuilder<LaboratoryEntity> builder)
    {
        builder.ToTable("Laboratories");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Code).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Address).IsRequired().HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.ContactPersonName).HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.ContactNumber).HasMaxLength(EntityConfiguration.ContactLength);
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Latitude));
        EntityConfiguration.ConfigureCoordinate(builder.Property(entity => entity.Longitude));
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasIndex(entity => entity.CityId);
        builder.HasIndex(entity => entity.AreaId);
    }
}
}
