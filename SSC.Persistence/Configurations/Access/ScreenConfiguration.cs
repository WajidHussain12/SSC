using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
internal sealed class ScreenConfiguration : IEntityTypeConfiguration<Screen>
{
    public void Configure(EntityTypeBuilder<Screen> builder)
    {
        builder.ToTable("Screens");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Code).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Module).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.AreaName).HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.ControllerName).HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.ActionName).HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Route).HasMaxLength(300);
        builder.Property(entity => entity.IconCssClass).HasMaxLength(100);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasIndex(entity => entity.Module);
    }
}
}
