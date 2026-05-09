namespace SSC.Domain.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTimeOffset CreatedAt { get; set; }

        public Guid? CreatedByUserId { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }

        public Guid? UpdatedByUserId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTimeOffset? DeletedAt { get; set; }

        public Guid? DeletedByUserId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
