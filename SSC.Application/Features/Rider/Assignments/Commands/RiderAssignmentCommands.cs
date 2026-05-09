using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.Rider.Pickup.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Rider.Assignments.Commands
{
    public sealed record StartPickupCommand(Guid RiderUserId, Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record ScanPickupBarcodeCommand(Guid RiderUserId, Guid AssignmentId, RiderBarcodeScanRequest Request)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record CompletePickupCommand(Guid RiderUserId, Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record DepartToLabCommand(Guid RiderUserId, Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record ArrivedAtLabCommand(Guid RiderUserId, Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record MarkDeliveredCommand(Guid RiderUserId, Guid AssignmentId, RiderWorkflowActionRequest Request)
        : IRequest<Result<BmuRiderAssignmentDto>>;
}
