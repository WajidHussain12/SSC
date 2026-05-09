namespace SSC.Persistence.Options
{
    public sealed class GeoFencingOptions
    {
        public const string SectionName = "GeoFencing";

        public bool Enabled { get; set; } = true;
        public decimal DefaultRadiusMeters { get; set; } = 100;
        public decimal MaxAllowedAccuracyMeters { get; set; } = 100;
        public bool EnableStrictValidation { get; set; } = true;
        public bool AllowProjectManagerOverride { get; set; }
    }
}
