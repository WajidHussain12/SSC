using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class RiderBmuAutoAssignmentRule : AuditableEntity
    {
        public Guid RiderId { get; set; }

        public Rider Rider { get; set; } = null!;

        public Guid RiderUserId { get; set; }

        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public int Priority { get; set; }

        public ICollection<BmuRiderAssignment> Assignments { get; set; } = new List<BmuRiderAssignment>();
    }
}
