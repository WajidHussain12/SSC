using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleCollectionConfirmation : AuditableEntity
    {
        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid ConfirmedByUserId { get; set; }

        public DateTimeOffset ConfirmedAt { get; set; }

        public SampleCollectionStatus Status { get; set; } = SampleCollectionStatus.Confirmed;

        public string? Remarks { get; set; }
    }
}
