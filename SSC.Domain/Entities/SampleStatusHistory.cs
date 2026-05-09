using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleStatusHistory : AppendOnlyEntity
    {
        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public SampleStatus? OldStatus { get; set; }

        public SampleStatus NewStatus { get; set; }

        public Guid ChangedByUserId { get; set; }

        public DateTimeOffset ChangedAt { get; set; }

        public string? Remarks { get; set; }
    }
}
