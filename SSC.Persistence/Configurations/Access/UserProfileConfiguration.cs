using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Access
{
internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.FullName).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Email).IsRequired().HasMaxLength(EntityConfiguration.EmailLength);
        builder.Property(entity => entity.ContactNumber).HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.WhatsAppNumber).HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.Address).HasMaxLength(EntityConfiguration.AddressLength);
        builder.Property(entity => entity.UserType).HasConversion<int>();
        builder.HasIndex(entity => entity.UserId).IsUnique();
        builder.HasIndex(entity => entity.UserType);
            builder.HasIndex(entity => entity.BmuId);
            builder.HasIndex(entity => entity.LaboratoryId);
            builder.HasIndex(entity => entity.RiderId);
    }
}
}
