using Microsoft.Extensions.Options;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Interfaces.Geofencing;
using SSC.Persistence.Options;

namespace SSC.Persistence.Services.Geofencing
{
    public sealed class RouteDistanceService : IRouteDistanceService
    {
        private readonly GoogleMapsOptions _options;
        private readonly IGeoDistanceService _distanceService;

        public RouteDistanceService(
            IOptions<GoogleMapsOptions> options,
            IGeoDistanceService distanceService)
        {
            _options = options.Value;
            _distanceService = distanceService;
        }

        public Task<RouteDistanceResultDto> CalculateAsync(
            decimal originLatitude,
            decimal originLongitude,
            decimal destinationLatitude,
            decimal destinationLongitude,
            CancellationToken cancellationToken = default)
        {
            var straightLine = _distanceService.CalculateDistanceMeters(
                originLatitude,
                originLongitude,
                destinationLatitude,
                destinationLongitude);

            if (!_options.Enabled || _options.UseMockProvider || string.IsNullOrWhiteSpace(_options.ServerApiKey))
            {
                return Task.FromResult(new RouteDistanceResultDto
                {
                    StraightLineDistanceMeters = straightLine,
                    RouteDistanceMeters = straightLine,
                    Provider = _options.Enabled && !_options.UseMockProvider ? "None" : "Mock",
                    Status = "Skipped",
                    Message = "Google Routes is disabled, in mock mode, or missing server key."
                });
            }

            return Task.FromResult(new RouteDistanceResultDto
            {
                StraightLineDistanceMeters = straightLine,
                Provider = "Google",
                Status = "ConfigurationRequired",
                Message = "Google Routes HTTP call is intentionally deferred until provider contract approval."
            });
        }
    }
}
