namespace SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs
{
    public sealed class AutoAssignmentRuleDto
    {
        public Guid Id { get; init; }
        public Guid RiderId { get; init; }
        public string RiderName { get; init; } = string.Empty;
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public Guid LaboratoryId { get; init; }
        public string LaboratoryName { get; init; } = string.Empty;
        public int Priority { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveAutoAssignmentRuleRequest
    {
        public Guid? Id { get; init; }
        public Guid RiderId { get; init; }
        public Guid BmuId { get; init; }
        public Guid LaboratoryId { get; init; }
        public int Priority { get; init; } = 1;
        public bool IsActive { get; init; } = true;
    }
}
