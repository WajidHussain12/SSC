using System.ComponentModel.DataAnnotations;

namespace SSC.Web.Models.PickupRequests
{
    public class PickupRequestViewModel
    {
        public Guid Id { get; init; }
        public string RequestNumber { get; init; } = string.Empty;
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public string? BmuCode { get; init; }
        public Guid? LabId { get; init; }
        public string? LabName { get; init; }
        public DateTimeOffset RequestedAt { get; init; }
        public int Status { get; init; }
        public bool IsUrgent { get; init; }
        public string? Remarks { get; init; }
        public int PendingSampleCount { get; init; }
        public Guid? AssignmentId { get; init; }
        public string? AssignedRiderName { get; init; }
        public DateTimeOffset? AssignedAt { get; init; }
        public DateTimeOffset? CancelledAt { get; init; }
        public string? CancellationReason { get; init; }
    }

    public sealed class PickupRequestDetailViewModel : PickupRequestViewModel
    {
        public IReadOnlyList<PickupRequestSampleViewModel> Samples { get; init; } = Array.Empty<PickupRequestSampleViewModel>();
        public IReadOnlyList<PickupRequestHistoryViewModel> History { get; init; } = Array.Empty<PickupRequestHistoryViewModel>();
    }

    public sealed class PickupRequestSampleViewModel
    {
        public Guid SampleTicketId { get; init; }
        public Guid SampleBarcodeId { get; init; }
        public string TicketNumber { get; init; } = string.Empty;
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public int Status { get; init; }
    }

    public sealed class PickupRequestHistoryViewModel
    {
        public DateTimeOffset CreatedAt { get; init; }
        public string ActionType { get; init; } = string.Empty;
        public string? OldStatus { get; init; }
        public string? NewStatus { get; init; }
        public string? Reason { get; init; }
        public string PerformedByRole { get; init; } = string.Empty;
    }

    public sealed class CreatePickupRequestViewModel
    {
        public Guid? BmuId { get; set; }
        public Guid? LabId { get; set; }
        public bool IsUrgent { get; set; }

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public int Platform { get; set; } = 1;
        public string? ClientActionId { get; set; }
        public string? IdempotencyKey { get; set; }
    }

    public sealed class CancelPickupRequestViewModel
    {
        [Required, MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public int Platform { get; set; } = 1;
    }

    public sealed class AssignPickupRequestsViewModel
    {
        [Required]
        public Guid RiderId { get; set; }

        public Guid? LabId { get; set; }

        public List<Guid> PickupRequestIds { get; set; } = new();

        public bool IsUrgent { get; set; }

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public int Platform { get; set; } = 1;
    }

    public sealed class AvailableRiderViewModel
    {
        public Guid RiderId { get; init; }
        public string RiderName { get; init; } = string.Empty;
        public string RiderCode { get; init; } = string.Empty;
        public int ActiveAssignmentCount { get; init; }
        public string AvailabilityStatus { get; init; } = string.Empty;
    }

    public sealed class PickupRequestPageViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public IReadOnlyList<PickupRequestViewModel> Requests { get; init; } = Array.Empty<PickupRequestViewModel>();
        public CreatePickupRequestViewModel Form { get; init; } = new();
        public IReadOnlyList<AvailableRiderViewModel> Riders { get; init; } = Array.Empty<AvailableRiderViewModel>();
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
