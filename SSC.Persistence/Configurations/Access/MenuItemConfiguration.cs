using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
    internal sealed class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            builder.ToTable("MenuItems");
            EntityConfiguration.ConfigureAuditable(builder);
            builder.Property(entity => entity.Code).IsRequired().HasMaxLength(100);
            builder.Property(entity => entity.Title).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
            builder.Property(entity => entity.IconCssClass).HasMaxLength(100);
            builder.Property(entity => entity.Route).HasMaxLength(300);
            builder.HasIndex(entity => entity.Code).IsUnique();
            builder.HasIndex(entity => entity.ScreenId);
            builder.HasIndex(entity => entity.ParentMenuItemId);
            builder.HasOne(entity => entity.ParentMenuItem)
                .WithMany(entity => entity.Children)
                .HasForeignKey(entity => entity.ParentMenuItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
