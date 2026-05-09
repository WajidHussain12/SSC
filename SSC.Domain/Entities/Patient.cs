using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class Patient : AuditableEntity
    {
        public string FullName { get; set; } = string.Empty;

        public string? Cnic { get; set; }

        public string ContactNumber { get; set; } = string.Empty;

        public string? WhatsAppNumber { get; set; }

        public string? Address { get; set; }

        public int? Age { get; set; }

        public Gender Gender { get; set; } = Gender.Unknown;

        public Guid? CityId { get; set; }

        public City? City { get; set; }

        public Guid? AreaId { get; set; }

        public Area? Area { get; set; }

        public string? ExternalReference { get; set; }

        public DateTimeOffset RegisteredAt { get; set; }

        public Guid? RegisteredByUserId { get; set; }

        public ICollection<SampleTicket> SampleTickets { get; set; } = new List<SampleTicket>();

        public ICollection<SampleBarcode> SampleBarcodes { get; set; } = new List<SampleBarcode>();
    }
}
