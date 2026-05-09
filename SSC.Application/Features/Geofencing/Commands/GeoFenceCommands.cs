using MediatR;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Geofencing.Commands
{
    public sealed record CreateGeoFenceLocationCommand(Guid CurrentUserId, SaveGeoFenceLocationRequest Request)
        : IRequest<Result<GeoFenceLocationDto>>;

    public sealed record UpdateGeoFenceLocationCommand(Guid CurrentUserId, Guid Id, SaveGeoFenceLocationRequest Request)
        : IRequest<Result<GeoFenceLocationDto>>;

    public sealed record SetGeoFenceLocationActiveCommand(Guid CurrentUserId, Guid Id, bool IsActive)
        : IRequest<Result<GeoFenceLocationDto>>;
}
