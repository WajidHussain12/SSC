using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.PickupQueue.Commands
{
    public sealed record AssignPickupRequestsCommand(Guid CurrentUserId, AssignPickupRequestsDto Request)
        : IRequest<Result<AssignmentResultDto>>;

    public sealed record ModifyPickupAssignmentCommand(Guid CurrentUserId, Guid AssignmentId, ModifyPickupAssignmentDto Request)
        : IRequest<Result<AssignmentResultDto>>;

    public sealed record CancelProjectManagerPickupRequestCommand(Guid CurrentUserId, Guid PickupRequestId, CancelPickupRequestDto Request)
        : IRequest<Result<PickupRequestDto>>;

    public sealed record CancelProjectManagerAssignmentCommand(Guid CurrentUserId, Guid AssignmentId, CancelPickupRequestDto Request)
        : IRequest<Result<AssignmentResultDto>>;
}
