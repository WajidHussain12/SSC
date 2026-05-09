using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;

namespace SSC.Application.Interfaces.Geofencing
{
    public interface IGeoDistanceService
    {
        decimal CalculateDistanceMeters(decimal latitude1, decimal longitude1, decimal latitude2, decimal longitude2);
    }

    public interface IGeoFenceValidationService
    {
        Task<GeoValidationResultDto> ValidateAndLogAsync(
            GeoValidationRequestDto request,
            CancellationToken cancellationToken = default);
    }

    public interface IGeoFenceManagementService
    {
        Task<Result<IReadOnlyList<GeoFenceLocationDto>>> GetLocationsAsync(
            Guid currentUserId,
            GeoFenceFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<Result<GeoFenceLocationDto>> GetLocationAsync(
            Guid currentUserId,
            Guid id,
            CancellationToken cancellationToken = default);

        Task<Result<GeoFenceLocationDto>> CreateLocationAsync(
            Guid currentUserId,
            SaveGeoFenceLocationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<GeoFenceLocationDto>> UpdateLocationAsync(
            Guid currentUserId,
            Guid id,
            SaveGeoFenceLocationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<GeoFenceLocationDto>> SetActiveAsync(
            Guid currentUserId,
            Guid id,
            bool isActive,
            CancellationToken cancellationToken = default);
    }

    public interface IRouteDistanceService
    {
        Task<RouteDistanceResultDto> CalculateAsync(
            decimal originLatitude,
            decimal originLongitude,
            decimal destinationLatitude,
            decimal destinationLongitude,
            CancellationToken cancellationToken = default);
    }
}
