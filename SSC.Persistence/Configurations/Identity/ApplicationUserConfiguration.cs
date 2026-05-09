using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Persistence.IdentityModels;

namespace SSC.Persistence.Configurations.Identity
{
    internal sealed class ApplicationUserConfiguration
        : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("Users");

            builder.Property(entity => entity.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(entity => entity.PhoneNumber)
                .HasMaxLength(30);

            builder.Property(entity => entity.CreatedBy)
                .HasMaxLength(100);

            builder.Property(entity => entity.UpdatedBy)
                .HasMaxLength(100);

            builder.Property(entity => entity.CreatedAt)
                .IsRequired();

            builder.Property(entity => entity.IsActive)
                .HasDefaultValue(true);

            builder.Property(entity => entity.IsDeleted)
                .HasDefaultValue(false);

            builder.HasIndex(entity => entity.CreatedAt);
            builder.HasIndex(entity => entity.IsActive);
            builder.HasIndex(entity => entity.IsDeleted);
        }
    }
}
