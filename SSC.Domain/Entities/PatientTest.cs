using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class PatientTest : AuditableEntity
    {
        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public Guid MedicalTestId { get; set; }

        public MedicalTest MedicalTest { get; set; } = null!;

        public LabReportStatus ReportStatus { get; set; } = LabReportStatus.Pending;

        public bool IsReportRequired { get; set; } = true;
    }
}
