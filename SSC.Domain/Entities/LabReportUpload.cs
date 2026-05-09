using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class LabReportUpload : AuditableEntity
    {
        public Guid LabReportId { get; set; }

        public LabReport LabReport { get; set; } = null!;

        public FileStorageType FileStorageType { get; set; }

        public UploadSource UploadSource { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string OriginalFileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public Guid UploadedByUserId { get; set; }

        public DateTimeOffset UploadedAt { get; set; }

        public bool IsFinal { get; set; } = true;

        public Guid? ReplacedByLabReportUploadId { get; set; }

        public LabReportUpload? ReplacedByLabReportUpload { get; set; }

        public string? ReplacementReason { get; set; }
    }
}
