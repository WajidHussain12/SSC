using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleBottle : AuditableEntity
    {
        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid? MedicalTestId { get; set; }

        public MedicalTest? MedicalTest { get; set; }

        public int BottleNumber { get; set; }

        public SampleCollectionStatus CollectionStatus { get; set; } = SampleCollectionStatus.Pending;

        public ICollection<SampleBarcode> SampleBarcodes { get; set; } = new List<SampleBarcode>();
    }
}
