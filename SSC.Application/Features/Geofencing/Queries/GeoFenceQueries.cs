using MediatR;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Geofencing.Queries
{
    public sealed record GetGeoFenceLocationsQuery(Guid CurrentUserId, GeoFenceFilterDto Filter)
        : IRequest<Result<IReadOnlyList<GeoFenceLocationDto>>>;

    public sealed record GetGeoFenceLocationQuery(Guid CurrentUserId, Guid Id)
        : IRequest<Result<GeoFenceLocationDto>>;
}
