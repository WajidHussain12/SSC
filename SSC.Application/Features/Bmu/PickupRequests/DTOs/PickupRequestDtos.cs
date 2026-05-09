using SSC.Domain.Enums;

namespace SSC.Application.Features.Bmu.PickupRequests.DTOs
{
    public sealed class PickupRequestFilterDto
    {
        public DateTimeOffset? DateFrom { get; init; }
        public DateTimeOffset? DateTo { get; init; }
        public string? Status { get; init; }
        public string? Search { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 25;
    }

    public sealed class CreatePickupRequestDto
    {
        public Guid? BmuId { get; init; }
        public Guid? LabId { get; init; }
        public DateTimeOffset? RequestedAt { get; init; }
        public bool IsUrgent { get; init; }
        public string? Remarks { get; init; }
        public WorkflowPlatform Platform { get; init; } = WorkflowPlatform.Web;
        public string? DeviceId { get; init; }
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public DateTimeOffset? CapturedAt { get; init; }
    }

    public sealed class CancelPickupRequestDto
    {
        public string Reason { get; init; } = string.Empty;
        public WorkflowPlatform Platform { get; init; } = WorkflowPlatform.Web;
        public string? ClientActionId { get; init; }
        public DateTimeOffset? CapturedAt { get; init; }
    }

    public class PickupRequestDto
    {
        public Guid Id { get; init; }
        public string RequestNumber { get; init; } = string.Empty;
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public string? BmuCode { get; init; }
        public Guid? LabId { get; init; }
        public string? LabName { get; init; }
        public DateTimeOffset RequestedAt { get; init; }
        public PickupRequestStatus Status { get; init; }
        public bool IsUrgent { get; init; }
        public string? Remarks { get; init; }
        public int PendingSampleCount { get; init; }
        public Guid? AssignmentId { get; init; }
        public string? AssignedRiderName { get; init; }
        public DateTimeOffset? AssignedAt { get; init; }
        public DateTimeOffset? CancelledAt { get; init; }
        public string? CancellationReason { get; init; }
    }

    public sealed class PickupRequestDetailDto : PickupRequestDto
    {
        public IReadOnlyList<PickupRequestSampleDto> Samples { get; init; } = Array.Empty<PickupRequestSampleDto>();
        public IReadOnlyList<PickupRequestHistoryDto> History { get; init; } = Array.Empty<PickupRequestHistoryDto>();
    }

    public sealed class PickupRequestSampleDto
    {
        public Guid SampleTicketId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public SampleStatus Status { get; init; }
    }

    public sealed class PickupRequestHistoryDto
    {
        public DateTimeOffset CreatedAt { get; init; }
        public string ActionType { get; init; } = string.Empty;
        public string? OldStatus { get; init; }
        public string? NewStatus { get; init; }
        public string? Reason { get; init; }
        public string PerformedByRole { get; init; } = string.Empty;
    }
}
