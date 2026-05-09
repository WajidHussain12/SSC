using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SSC.Domain.Common;

namespace SSC.Persistence.Configurations
{
    internal static class EntityConfiguration
    {
        public const int CodeLength = 64;
        public const int NameLength = 150;
        public const int ContactLength = 32;
        public const int EmailLength = 256;
        public const int AddressLength = 500;
        public const int PathLength = 700;
        public const int RemarksLength = 1000;

        public static void ConfigureBase<TEntity>(EntityTypeBuilder<TEntity> builder)
            where TEntity : BaseEntity
        {
            builder.HasKey(entity => entity.Id);
        }

        public static void ConfigureAuditable<TEntity>(EntityTypeBuilder<TEntity> builder)
            where TEntity : AuditableEntity
        {
            ConfigureBase(builder);
            builder.Property(entity => entity.CreatedAt).IsRequired();
            builder.Property(entity => entity.IsActive).HasDefaultValue(true);
            builder.Property(entity => entity.IsDeleted).HasDefaultValue(false);
            builder.HasIndex(entity => entity.CreatedAt);
            builder.HasIndex(entity => entity.IsActive);
            builder.HasIndex(entity => entity.IsDeleted);
        }

        public static void ConfigureAppendOnly<TEntity>(EntityTypeBuilder<TEntity> builder)
            where TEntity : AppendOnlyEntity
        {
            ConfigureBase(builder);
            builder.Property(entity => entity.CreatedAt).IsRequired();
            builder.HasIndex(entity => entity.CreatedAt);
        }

        public static PropertyBuilder<decimal?> ConfigureCoordinate(
            PropertyBuilder<decimal?> propertyBuilder)
        {
            return propertyBuilder.HasPrecision(10, 7);
        }
    }
}
