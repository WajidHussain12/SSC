using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class GeoFenceLocation : AuditableEntity
    {
        public GeoFenceEntityType EntityType { get; set; }

        public Guid EntityId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public decimal RadiusMeters { get; set; }
    }
}
