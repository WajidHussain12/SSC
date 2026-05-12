using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class BmuRiderAssignment : AuditableEntity
    {
        public string AssignmentNumber { get; set; } = string.Empty;

        public Guid RiderId { get; set; }

        public Rider Rider { get; set; } = null!;

        public Guid RiderUserId { get; set; }

        public Guid BmuId { get; set; }

        public Bmu Bmu { get; set; } = null!;

        public Guid LaboratoryId { get; set; }

        public Laboratory Laboratory { get; set; } = null!;

        public Guid AssignedByProjectManagerUserId { get; set; }

        public DateTimeOffset AssignedAt { get; set; }

        public BmuRiderAssignmentStatus Status { get; set; } = BmuRiderAssignmentStatus.Assigned;

        public bool IsAutoAssigned { get; set; }

        public Guid? AutoAssignmentRuleId { get; set; }

        public RiderBmuAutoAssignmentRule? AutoAssignmentRule { get; set; }

        public DateTimeOffset? StartedAt { get; set; }

        public DateTimeOffset? PickupCompletedAt { get; set; }

        public DateTimeOffset? DepartedToLabAt { get; set; }

        public DateTimeOffset? ArrivedAtLabAt { get; set; }

        public DateTimeOffset? LabConfirmedAt { get; set; }

        public int? TargetDeliveryMinutes { get; set; }

        public DateTimeOffset? TargetDeliveryDeadline { get; set; }

        public DeliveryTimingStatus TimingStatus { get; set; } = DeliveryTimingStatus.Pending;

        public WorkflowPlatform Platform { get; set; } = WorkflowPlatform.Web;

        // Pickup geofence snapshot (denormalised from TaskGeoFenceLog so KPIs/listings can query directly per BRD §7.4).
        public decimal? PickupLatitude { get; set; }

        public decimal? PickupLongitude { get; set; }

        public decimal? PickupDistanceMeters { get; set; }

        public decimal? PickupAllowedRadiusMeters { get; set; }

        public bool? IsPickupInsideGeofence { get; set; }

        public decimal? PickupAccuracyMeters { get; set; }

        public DateTimeOffset? PickupGeoValidatedAt { get; set; }

        public bool PickupOverrideUsed { get; set; }

        // Delivery geofence snapshot (denormalised per BRD §7.4).
        public decimal? DeliveryLatitude { get; set; }

        public decimal? DeliveryLongitude { get; set; }

        public decimal? DeliveryDistanceMeters { get; set; }

        public decimal? DeliveryAllowedRadiusMeters { get; set; }

        public bool? IsDeliveryInsideGeofence { get; set; }

        public decimal? DeliveryAccuracyMeters { get; set; }

        public DateTimeOffset? DeliveryGeoValidatedAt { get; set; }

        public bool DeliveryOverrideUsed { get; set; }

        // Road distance from BMU → Lab (populated by RouteDistanceService when Google Routes is available; otherwise nullable).
        public decimal? RouteDistanceMeters { get; set; }

        public ICollection<BmuRiderAssignmentItem> Items { get; set; } = new List<BmuRiderAssignmentItem>();

        public RiderJourney? RiderJourney { get; set; }

        public ICollection<PickupRequest> PickupRequests { get; set; } = new List<PickupRequest>();

        public ICollection<BmuRiderAssignmentHistory> AssignmentHistories { get; set; } = new List<BmuRiderAssignmentHistory>();
    }
}
