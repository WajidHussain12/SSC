using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Effect).HasConversion<int>();
        builder.HasIndex(entity => new { entity.RoleId, entity.PermissionId }).IsUnique();
        builder.HasIndex(entity => new { entity.RoleId, entity.ScreenId });
        builder.HasIndex(entity => entity.RoleId);
        builder.HasIndex(entity => entity.ScreenId);
    }
}
}
