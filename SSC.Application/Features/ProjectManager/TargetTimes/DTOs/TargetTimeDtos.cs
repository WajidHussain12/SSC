namespace SSC.Application.Features.ProjectManager.TargetTimes.DTOs
{
    public sealed class TargetDeliveryTimeDto
    {
        public Guid Id { get; init; }
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public Guid LaboratoryId { get; init; }
        public string LaboratoryName { get; init; } = string.Empty;
        public int TargetMinutes { get; init; }
        public DateTimeOffset EffectiveFrom { get; init; }
        public DateTimeOffset? EffectiveTo { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveTargetDeliveryTimeRequest
    {
        public Guid? Id { get; init; }
        public Guid BmuId { get; init; }
        public Guid LaboratoryId { get; init; }
        public int TargetMinutes { get; init; }
        public DateTimeOffset? EffectiveFrom { get; init; }
        public DateTimeOffset? EffectiveTo { get; init; }
        public bool IsActive { get; init; } = true;
    }
}
