using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class Laboratory : AuditableEntity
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

        public ICollection<Bmu> ConnectedBmus { get; set; } = new List<Bmu>();

        public ICollection<SampleTicket> SampleTickets { get; set; } = new List<SampleTicket>();

        public ICollection<LaboratorySampleReceiving> SampleReceivings { get; set; } = new List<LaboratorySampleReceiving>();

        public ICollection<LabReport> LabReports { get; set; } = new List<LabReport>();

        public ICollection<BmuRiderAssignment> BmuRiderAssignments { get; set; } = new List<BmuRiderAssignment>();

        public ICollection<RiderBmuAutoAssignmentRule> AutoAssignmentRules { get; set; } = new List<RiderBmuAutoAssignmentRule>();
    }
}
