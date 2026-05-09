using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class LaboratorySampleReceiving : AuditableEntity
    {
        public string ReceivingNumber { get; set; } = string.Empty;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public Guid? BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment? BmuRiderAssignment { get; set; }

        public Guid? RiderId { get; set; }

        public Rider? Rider { get; set; }

        public Guid? RiderUserId { get; set; }

        public Guid ReceivedByUserId { get; set; }

        public DateTimeOffset ReceivedAt { get; set; }

        public LabReceivingStatus Status { get; set; } = LabReceivingStatus.Pending;

        public string? Remarks { get; set; }

        public ICollection<LaboratorySampleReceivingItem> Items { get; set; } = new List<LaboratorySampleReceivingItem>();
    }
}
