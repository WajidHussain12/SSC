using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Code).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Description).HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.Module).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasIndex(entity => entity.Module);
    }
}
}
