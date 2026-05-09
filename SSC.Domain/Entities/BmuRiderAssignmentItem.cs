using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class BmuRiderAssignmentItem : AuditableEntity
    {
        public Guid BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment BmuRiderAssignment { get; set; } = null!;

        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid SampleBarcodeId { get; set; }

        public SampleBarcode SampleBarcode { get; set; } = null!;

        public SampleStatus Status { get; set; } = SampleStatus.AssignedToRider;

        public DateTimeOffset? PickupScannedAt { get; set; }

        public DateTimeOffset? LabReceivedAt { get; set; }

        public string? Remarks { get; set; }
    }
}
