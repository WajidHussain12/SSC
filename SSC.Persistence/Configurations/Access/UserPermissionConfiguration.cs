using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
internal sealed class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
    public void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        builder.ToTable("UserPermissions");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Effect).HasConversion<int>();
        builder.HasIndex(entity => new { entity.UserId, entity.PermissionId }).IsUnique();
        builder.HasIndex(entity => new { entity.UserId, entity.ScreenId });
        builder.HasIndex(entity => entity.UserId);
        builder.HasIndex(entity => entity.ScreenId);
    }
}
}
