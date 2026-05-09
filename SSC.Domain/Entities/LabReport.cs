using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class LabReport : AuditableEntity
    {
        public string ReportNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid? SampleBarcodeId { get; set; }

        public SampleBarcode? SampleBarcode { get; set; }

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public LabReportStatus Status { get; set; } = LabReportStatus.Pending;

        public Guid? MarkedReadyByUserId { get; set; }

        public DateTimeOffset? MarkedReadyAt { get; set; }

        public bool IsFinalized { get; set; }

        public Guid? FinalizedByUserId { get; set; }

        public DateTimeOffset? FinalizedAt { get; set; }

        public ICollection<LabReportTest> Tests { get; set; } = new List<LabReportTest>();

        public ICollection<LabReportUpload> Uploads { get; set; } = new List<LabReportUpload>();

        public ICollection<LabReportStatusHistory> StatusHistories { get; set; } = new List<LabReportStatusHistory>();
    }
}
