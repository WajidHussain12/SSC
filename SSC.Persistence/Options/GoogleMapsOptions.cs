namespace SSC.Persistence.Options
{
    public sealed class GoogleMapsOptions
    {
        public const string SectionName = "GoogleMaps";

        public bool Enabled { get; set; } = true;
        public string WebApiKey { get; set; } = string.Empty;
        public string ServerApiKey { get; set; } = string.Empty;
        public bool UseMockProvider { get; set; } = true;
        public string RoutesApiBaseUrl { get; set; } = "https://routes.googleapis.com";
        public string GeocodingApiBaseUrl { get; set; } = "https://maps.googleapis.com/maps/api/geocode/json";
        public string DefaultCountry { get; set; } = "PK";
    }
}
