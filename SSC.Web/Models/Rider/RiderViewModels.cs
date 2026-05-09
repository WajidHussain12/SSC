namespace SSC.Web.Models.Rider
{
    public sealed class RiderBarcodeScanViewModel
    {
        public string BarcodeValue { get; set; } = string.Empty;
        public string CNNumber { get; set; } = string.Empty;
        public int ScanSource { get; set; } = 2;
        public string Platform { get; set; } = "Web";
        public DateTimeOffset? CapturedAt { get; set; }
        public string? ClientActionId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? AccuracyMeters { get; set; }
    }

    public sealed class RiderWorkflowActionViewModel
    {
        public string Platform { get; set; } = "Web";
        public DateTimeOffset? CapturedAt { get; set; }
        public string? ClientActionId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? AccuracyMeters { get; set; }
        public string? Remarks { get; set; }
    }
}
