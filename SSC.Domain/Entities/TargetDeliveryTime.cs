using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class TargetDeliveryTime : AuditableEntity
    {
        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public int TargetMinutes { get; set; }

        public DateTimeOffset EffectiveFrom { get; set; }

        public DateTimeOffset? EffectiveTo { get; set; }

    }
}
