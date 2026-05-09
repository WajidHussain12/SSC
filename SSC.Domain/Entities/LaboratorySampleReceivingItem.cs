using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class LaboratorySampleReceivingItem : AuditableEntity
    {
        public Guid LaboratorySampleReceivingId { get; set; }

        public LaboratorySampleReceiving LaboratorySampleReceiving { get; set; } = null!;

        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid SampleBarcodeId { get; set; }

        public SampleBarcode SampleBarcode { get; set; } = null!;

        public string BarcodeValue { get; set; } = string.Empty;

        public string CNNumber { get; set; } = string.Empty;

        public LabSampleCondition Condition { get; set; } = LabSampleCondition.Received;

        public DateTimeOffset? ReceivedAt { get; set; }

        public Guid? ReceivedByUserId { get; set; }

        public string? Remarks { get; set; }
    }
}
