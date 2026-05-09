using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleBarcode : AuditableEntity
    {
        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid? SampleBottleId { get; set; }

        public SampleBottle? SampleBottle { get; set; }

        public string BarcodeValue { get; set; } = string.Empty;

        public string CNNumber { get; set; } = string.Empty;

        public BarcodeStatus BarcodeStatus { get; set; } = BarcodeStatus.Available;

        public SampleStatus CurrentSampleStatus { get; set; } = SampleStatus.Registered;

        public bool IsUsed { get; set; }

        public Guid? UsedByBmuUserId { get; set; }

        public DateTimeOffset? UsedAt { get; set; }

        public ICollection<SampleBarcodeScanHistory> ScanHistories { get; set; } = new List<SampleBarcodeScanHistory>();

        public ICollection<LaboratorySampleReceivingItem> LaboratoryReceivingItems { get; set; } = new List<LaboratorySampleReceivingItem>();
    }
}
