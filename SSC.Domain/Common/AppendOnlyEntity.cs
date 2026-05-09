namespace SSC.Domain.Common
{
    public abstract class AppendOnlyEntity : BaseEntity
    {
        public DateTimeOffset CreatedAt { get; set; }

        public Guid? CreatedByUserId { get; set; }
    }
}
