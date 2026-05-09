using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.PickupRequests.Queries
{
    public sealed record GetBmuPickupRequestsQuery(Guid CurrentUserId, PickupRequestFilterDto Filter)
        : IRequest<Result<IReadOnlyList<PickupRequestDto>>>;

    public sealed record GetPickupRequestDetailQuery(Guid CurrentUserId, Guid PickupRequestId)
        : IRequest<Result<PickupRequestDetailDto>>;
}
