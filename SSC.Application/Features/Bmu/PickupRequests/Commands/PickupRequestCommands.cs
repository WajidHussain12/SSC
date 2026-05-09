using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.PickupRequests.Commands
{
    public sealed record CreatePickupRequestCommand(Guid CurrentUserId, CreatePickupRequestDto Request)
        : IRequest<Result<PickupRequestDto>>;

    public sealed record CancelPickupRequestCommand(Guid CurrentUserId, Guid PickupRequestId, CancelPickupRequestDto Request)
        : IRequest<Result<PickupRequestDto>>;
}
