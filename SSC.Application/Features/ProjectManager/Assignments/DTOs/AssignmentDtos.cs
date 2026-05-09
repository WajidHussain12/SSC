using SSC.Domain.Enums;

namespace SSC.Application.Features.ProjectManager.Assignments.DTOs
{
    public sealed class BmuPendingSampleSummaryDto
    {
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public int PendingTickets { get; init; }
        public int PendingBarcodes { get; init; }
        public Guid? ConnectedLaboratoryId { get; init; }
        public string? ConnectedLaboratoryName { get; init; }
    }

    public sealed class ActiveRiderDto
    {
        public Guid RiderId { get; init; }
        public Guid RiderUserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string ContactNumber { get; init; } = string.Empty;
    }

    public sealed class CreateBmuRiderAssignmentRequest
    {
        public Guid RiderId { get; init; }
        public Guid BmuId { get; init; }
        public Guid LaboratoryId { get; init; }
        public bool IsAutoAssigned { get; init; }
        public Guid? AutoAssignmentRuleId { get; init; }
    }

    public sealed class BmuRiderAssignmentItemDto
    {
        public Guid Id { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public SampleStatus Status { get; init; }
        public DateTimeOffset? PickupScannedAt { get; init; }
    }

    public sealed class BmuRiderAssignmentDto
    {
        public Guid Id { get; init; }
        public string AssignmentNumber { get; init; } = string.Empty;
        public string RiderName { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public BmuRiderAssignmentStatus Status { get; init; }
        public DateTimeOffset AssignedAt { get; init; }
        public DateTimeOffset? StartedAt { get; init; }
        public DateTimeOffset? PickupCompletedAt { get; init; }
        public DateTimeOffset? DepartedToLabAt { get; init; }
        public DateTimeOffset? ArrivedAtLabAt { get; init; }
        public int TotalItems { get; init; }
        public int PickupScannedItems { get; init; }
        public int? TargetDeliveryMinutes { get; init; }
        public DateTimeOffset? TargetDeliveryDeadline { get; init; }
        public DeliveryTimingStatus TimingStatus { get; init; }
        public IReadOnlyList<BmuRiderAssignmentItemDto> Items { get; init; } = Array.Empty<BmuRiderAssignmentItemDto>();
    }
}
