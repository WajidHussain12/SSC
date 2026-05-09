using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class Bmu : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? ContactPersonName { get; set; }

        public string? ContactNumber { get; set; }

        public Guid CityId { get; set; }

        public City City { get; set; } = null!;

        public Guid? AreaId { get; set; }

        public Area? Area { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public Guid? ConnectedLaboratoryId { get; set; }

        public Laboratory? ConnectedLaboratory { get; set; }

        public ICollection<SampleTicket> SampleTickets { get; set; } = new List<SampleTicket>();

        public ICollection<BmuRiderAssignment> RiderAssignments { get; set; } = new List<BmuRiderAssignment>();

        public ICollection<RiderBmuAutoAssignmentRule> AutoAssignmentRules { get; set; } = new List<RiderBmuAutoAssignmentRule>();
    }
}
