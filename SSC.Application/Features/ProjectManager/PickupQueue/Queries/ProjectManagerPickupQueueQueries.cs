using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.PickupQueue.Queries
{
    public sealed record GetProjectManagerPickupQueueQuery(Guid CurrentUserId, PickupRequestFilterDto Filter)
        : IRequest<Result<IReadOnlyList<PickupRequestDto>>>;

    public sealed record GetProjectManagerPickupRequestDetailQuery(Guid CurrentUserId, Guid PickupRequestId)
        : IRequest<Result<PickupRequestDetailDto>>;

    public sealed record GetAvailableRidersForQueueQuery(Guid CurrentUserId, Guid? BmuId, Guid? LabId, bool IncludeBusy)
        : IRequest<Result<IReadOnlyList<AvailableRiderDto>>>;
}
