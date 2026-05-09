using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class Area : AuditableEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Code { get; set; }

        public string? PostalCode { get; set; }

        public Guid CityId { get; set; }

        public City City { get; set; } = null!;

        public ICollection<Bmu> Bmus { get; set; } = new List<Bmu>();

        public ICollection<Laboratory> Laboratories { get; set; } = new List<Laboratory>();

        public ICollection<Rider> Riders { get; set; } = new List<Rider>();
    }
}
