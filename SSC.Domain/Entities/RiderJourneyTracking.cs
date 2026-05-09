using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class RiderJourneyTracking : AppendOnlyEntity
    {
        public Guid RiderJourneyId { get; set; }

        public RiderJourney RiderJourney { get; set; } = null!;

        public DateTimeOffset TrackedAt { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? Remarks { get; set; }
    }
}
