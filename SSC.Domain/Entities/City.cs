using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class City : AuditableEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Code { get; set; }

        public ICollection<Area> Areas { get; set; } = new List<Area>();

        public ICollection<Bmu> Bmus { get; set; } = new List<Bmu>();

        public ICollection<Laboratory> Laboratories { get; set; } = new List<Laboratory>();

        public ICollection<Rider> Riders { get; set; } = new List<Rider>();
    }
}
