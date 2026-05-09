using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class LocationRoute : AuditableEntity
    {
        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public string FromAddress { get; set; } = string.Empty;

        public string ToAddress { get; set; } = string.Empty;

        public decimal? DistanceInKilometers { get; set; }
    }
}
