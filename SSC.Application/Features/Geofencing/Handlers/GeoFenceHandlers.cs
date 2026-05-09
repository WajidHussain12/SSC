using MediatR;
using SSC.Application.Features.Geofencing.Commands;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Features.Geofencing.Queries;
using SSC.Application.Interfaces.Geofencing;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Geofencing.Handlers
{
    public sealed class GeoFenceHandlers :
        IRequestHandler<GetGeoFenceLocationsQuery, Result<IReadOnlyList<GeoFenceLocationDto>>>,
        IRequestHandler<GetGeoFenceLocationQuery, Result<GeoFenceLocationDto>>,
        IRequestHandler<CreateGeoFenceLocationCommand, Result<GeoFenceLocationDto>>,
        IRequestHandler<UpdateGeoFenceLocationCommand, Result<GeoFenceLocationDto>>,
        IRequestHandler<SetGeoFenceLocationActiveCommand, Result<GeoFenceLocationDto>>
    {
        private readonly IGeoFenceManagementService _service;

        public GeoFenceHandlers(IGeoFenceManagementService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<GeoFenceLocationDto>>> Handle(GetGeoFenceLocationsQuery request, CancellationToken cancellationToken) =>
            _service.GetLocationsAsync(request.CurrentUserId, request.Filter, cancellationToken);

        public Task<Result<GeoFenceLocationDto>> Handle(GetGeoFenceLocationQuery request, CancellationToken cancellationToken) =>
            _service.GetLocationAsync(request.CurrentUserId, request.Id, cancellationToken);

        public Task<Result<GeoFenceLocationDto>> Handle(CreateGeoFenceLocationCommand request, CancellationToken cancellationToken) =>
            _service.CreateLocationAsync(request.CurrentUserId, request.Request, cancellationToken);

        public Task<Result<GeoFenceLocationDto>> Handle(UpdateGeoFenceLocationCommand request, CancellationToken cancellationToken) =>
            _service.UpdateLocationAsync(request.CurrentUserId, request.Id, request.Request, cancellationToken);

        public Task<Result<GeoFenceLocationDto>> Handle(SetGeoFenceLocationActiveCommand request, CancellationToken cancellationToken) =>
            _service.SetActiveAsync(request.CurrentUserId, request.Id, request.IsActive, cancellationToken);
    }
}
