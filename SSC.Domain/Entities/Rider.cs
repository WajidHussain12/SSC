using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class Rider : AuditableEntity
    {
        public Guid RiderUserId { get; set; }

        public RiderType RiderType { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string? WhatsAppNumber { get; set; }

        public string? Address { get; set; }

        public Guid? CityId { get; set; }

        public City? City { get; set; }

        public Guid? AreaId { get; set; }

        public Area? Area { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public ICollection<BmuRiderAssignment> BmuRiderAssignments { get; set; } = new List<BmuRiderAssignment>();

        public ICollection<RiderBmuAutoAssignmentRule> AutoAssignmentRules { get; set; } = new List<RiderBmuAutoAssignmentRule>();
    }
}
