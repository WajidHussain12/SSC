using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Domain.Enums;

namespace SSC.Application.Features.ProjectManager.PickupQueue.DTOs
{
    public sealed class AssignPickupRequestsDto
    {
        public Guid RiderId { get; init; }
        public Guid? LabId { get; init; }
        public IReadOnlyList<Guid> PickupRequestIds { get; init; } = Array.Empty<Guid>();
        public IReadOnlyList<Guid> BmuIds { get; init; } = Array.Empty<Guid>();
        public DateTimeOffset? AssignmentDate { get; init; }
        public string? Remarks { get; init; }
        public bool IsUrgent { get; init; }
        public WorkflowPlatform Platform { get; init; } = WorkflowPlatform.Web;
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
    }

    public sealed class ModifyPickupAssignmentDto
    {
        public Guid? NewRiderId { get; init; }
        public Guid? LabId { get; init; }
        public IReadOnlyList<Guid> AddPickupRequestIds { get; init; } = Array.Empty<Guid>();
        public IReadOnlyList<Guid> RemovePickupRequestIds { get; init; } = Array.Empty<Guid>();
        public string Reason { get; init; } = string.Empty;
        public WorkflowPlatform Platform { get; init; } = WorkflowPlatform.Web;
    }

    public sealed class AvailableRiderDto
    {
        public Guid RiderId { get; init; }
        public string RiderName { get; init; } = string.Empty;
        public string RiderCode { get; init; } = string.Empty;
        public int ActiveAssignmentCount { get; init; }
        public string AvailabilityStatus { get; init; } = string.Empty;
    }

    public sealed class AssignmentResultDto
    {
        public IReadOnlyList<BmuRiderAssignmentDto> Assignments { get; init; } = Array.Empty<BmuRiderAssignmentDto>();
        public IReadOnlyList<PickupRequestDto> PickupRequests { get; init; } = Array.Empty<PickupRequestDto>();
    }
}
