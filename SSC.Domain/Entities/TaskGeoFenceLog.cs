using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class TaskGeoFenceLog : AppendOnlyEntity
    {
        public Guid? PickupRequestId { get; set; }

        public PickupRequest? PickupRequest { get; set; }

        public Guid? BmuRiderAssignmentId { get; set; }

        public BmuRiderAssignment? BmuRiderAssignment { get; set; }

        public Guid? SampleTicketId { get; set; }

        public SampleTicket? SampleTicket { get; set; }

        public Guid? RiderId { get; set; }

        public GeoFenceEventType EventType { get; set; }

        public GeoFenceEntityType TargetEntityType { get; set; }

        public Guid TargetEntityId { get; set; }

        public decimal? RiderLatitude { get; set; }

        public decimal? RiderLongitude { get; set; }

        public decimal? TargetLatitude { get; set; }

        public decimal? TargetLongitude { get; set; }

        public decimal? DistanceMeters { get; set; }

        public decimal? AllowedRadiusMeters { get; set; }

        public bool? IsInsideGeofence { get; set; }

        public decimal? AccuracyMeters { get; set; }

        public WorkflowPlatform Platform { get; set; } = WorkflowPlatform.Web;

        public DateTimeOffset CapturedAt { get; set; }

        public DateTimeOffset ServerReceivedAt { get; set; }

        public string? ValidationMessage { get; set; }
    }
}
