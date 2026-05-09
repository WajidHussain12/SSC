using SSC.Application.Interfaces.Geofencing;

namespace SSC.Persistence.Services.Geofencing
{
    public sealed class GeoDistanceService : IGeoDistanceService
    {
        public decimal CalculateDistanceMeters(decimal latitude1, decimal longitude1, decimal latitude2, decimal longitude2)
        {
            const double earthRadiusMeters = 6371000d;
            var lat1 = DegreesToRadians((double)latitude1);
            var lat2 = DegreesToRadians((double)latitude2);
            var deltaLat = DegreesToRadians((double)(latitude2 - latitude1));
            var deltaLon = DegreesToRadians((double)(longitude2 - longitude1));

            var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                    Math.Cos(lat1) * Math.Cos(lat2) *
                    Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return (decimal)Math.Round(earthRadiusMeters * c, 2);
        }

        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180d;
    }
}
