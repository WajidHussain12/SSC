using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleIssueFeedback : AuditableEntity
    {
        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid? SampleBarcodeId { get; set; }

        public SampleBarcode? SampleBarcode { get; set; }

        public Guid? LaboratorySampleReceivingItemId { get; set; }

        public LaboratorySampleReceivingItem? LaboratorySampleReceivingItem { get; set; }

        public SampleIssueType IssueType { get; set; }

        public string Remarks { get; set; } = string.Empty;

        public Guid ReportedByUserId { get; set; }

        public DateTimeOffset ReportedAt { get; set; }

        public bool IsResolved { get; set; }

        public string? ResolutionRemarks { get; set; }
    }
}
