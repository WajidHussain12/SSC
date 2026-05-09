using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class LabReportStatusHistory : AppendOnlyEntity
    {
        public Guid LabReportId { get; set; }

        public LabReport LabReport { get; set; } = null!;

        public LabReportStatus? OldStatus { get; set; }

        public LabReportStatus NewStatus { get; set; }

        public Guid ChangedByUserId { get; set; }

        public DateTimeOffset ChangedAt { get; set; }

        public string? Remarks { get; set; }
    }
}
