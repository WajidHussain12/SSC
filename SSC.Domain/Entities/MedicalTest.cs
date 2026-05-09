using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class MedicalTest : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DefaultBottleQuantity { get; set; } = 1;

        public ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();
    }
}
