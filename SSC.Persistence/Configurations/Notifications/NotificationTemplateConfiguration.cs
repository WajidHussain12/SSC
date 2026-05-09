using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Notifications
{
internal sealed class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("NotificationTemplates");
        EntityConfiguration.ConfigureAuditable(builder);
        builder.Property(entity => entity.Code).IsRequired().HasMaxLength(EntityConfiguration.CodeLength);
        builder.Property(entity => entity.Name).IsRequired().HasMaxLength(EntityConfiguration.NameLength);
        builder.Property(entity => entity.Type).HasConversion<int>();
        builder.Property(entity => entity.Channel).HasConversion<int>();
        builder.Property(entity => entity.SubjectTemplate).HasMaxLength(255);
        builder.Property(entity => entity.BodyTemplate).IsRequired().HasMaxLength(4000);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasIndex(entity => new { entity.Type, entity.Channel });
    }
}
}
