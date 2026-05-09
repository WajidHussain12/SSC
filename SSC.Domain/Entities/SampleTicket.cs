using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleTicket : AuditableEntity
    {
        public string TicketNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid? LaboratoryId { get; set; }

        public Laboratory? Laboratory { get; set; }

        public Guid BmuUserId { get; set; }

        public DateTimeOffset RegistrationTime { get; set; }

        public SampleStatus Status { get; set; } = SampleStatus.Registered;

        public SampleCollectionStatus CollectionStatus { get; set; } = SampleCollectionStatus.Pending;

        public ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();

        public ICollection<SampleBottle> SampleBottles { get; set; } = new List<SampleBottle>();

        public ICollection<SampleBarcode> SampleBarcodes { get; set; } = new List<SampleBarcode>();

        public ICollection<SampleStatusHistory> StatusHistories { get; set; } = new List<SampleStatusHistory>();

        public ICollection<SampleBarcodeScanHistory> ScanHistories { get; set; } = new List<SampleBarcodeScanHistory>();
    }
}
