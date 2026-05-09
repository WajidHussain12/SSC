using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class LabReportTest : AuditableEntity
    {
        public Guid LabReportId { get; set; }

        public LabReport LabReport { get; set; } = null!;

        public Guid PatientTestId { get; set; }

        public PatientTest PatientTest { get; set; } = null!;

        public Guid MedicalTestId { get; set; }

        public MedicalTest MedicalTest { get; set; } = null!;

        public bool IsReady { get; set; }

        public DateTimeOffset? ReadyAt { get; set; }
    }
}
