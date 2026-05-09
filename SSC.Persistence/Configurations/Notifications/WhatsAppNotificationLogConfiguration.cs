using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Entities;
using SSC.Persistence.Configurations;

namespace SSC.Persistence.Configurations.Notifications
{
internal sealed class WhatsAppNotificationLogConfiguration : IEntityTypeConfiguration<WhatsAppNotificationLog>
{
    public void Configure(EntityTypeBuilder<WhatsAppNotificationLog> builder)
    {
        builder.ToTable("WhatsAppNotificationLogs");
        EntityConfiguration.ConfigureAppendOnly(builder);
        builder.Property(entity => entity.Recipient).IsRequired().HasMaxLength(EntityConfiguration.ContactLength);
        builder.Property(entity => entity.Message).IsRequired().HasMaxLength(2000);
        builder.Property(entity => entity.AttachmentPath).HasMaxLength(EntityConfiguration.PathLength);
        builder.Property(entity => entity.Type).HasConversion<int>();
        builder.Property(entity => entity.Channel).HasConversion<int>();
        builder.Property(entity => entity.Status).HasConversion<int>();
        builder.Property(entity => entity.ProviderResponse).HasMaxLength(2000);
        builder.Property(entity => entity.ErrorMessage).HasMaxLength(2000);
        builder.HasIndex(entity => entity.PatientId);
        builder.HasIndex(entity => entity.SampleTicketId);
        builder.HasIndex(entity => entity.LabReportId);
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.SentAt);
    }
}
}

