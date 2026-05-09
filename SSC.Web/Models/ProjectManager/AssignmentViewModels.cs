using System.ComponentModel.DataAnnotations;
using SSC.Web.Models.Admin;

namespace SSC.Web.Models.ProjectManager
{
    public sealed class BmuPendingSampleSummaryViewModel
    {
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public int PendingTickets { get; init; }
        public int PendingBarcodes { get; init; }
        public Guid? ConnectedLaboratoryId { get; init; }
        public string? ConnectedLaboratoryName { get; init; }
    }

    public sealed class ActiveRiderViewModel
    {
        public Guid RiderId { get; init; }
        public Guid RiderUserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string ContactNumber { get; init; } = string.Empty;
    }

    public sealed class CreateBmuRiderAssignmentViewModel
    {
        [Required]
        public Guid RiderId { get; set; }

        [Required]
        public Guid BmuId { get; set; }

        [Required]
        public Guid LaboratoryId { get; set; }
    }

    public sealed class BmuRiderAssignmentItemViewModel
    {
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;
        public int Status { get; init; }
        public DateTimeOffset? PickupScannedAt { get; init; }
    }

    public sealed class BmuRiderAssignmentViewModel
    {
        public Guid Id { get; init; }
        public string AssignmentNumber { get; init; } = string.Empty;
        public string RiderName { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public int Status { get; init; }
        public DateTimeOffset AssignedAt { get; init; }
        public DateTimeOffset? StartedAt { get; init; }
        public DateTimeOffset? PickupCompletedAt { get; init; }
        public DateTimeOffset? DepartedToLabAt { get; init; }
        public DateTimeOffset? ArrivedAtLabAt { get; init; }
        public int TotalItems { get; init; }
        public int PickupScannedItems { get; init; }
        public int? TargetDeliveryMinutes { get; init; }
        public DateTimeOffset? TargetDeliveryDeadline { get; init; }
        public int TimingStatus { get; init; }
        public IReadOnlyList<BmuRiderAssignmentItemViewModel> Items { get; init; } = Array.Empty<BmuRiderAssignmentItemViewModel>();
    }

    public sealed class AssignmentCreatePageViewModel
    {
        public CreateBmuRiderAssignmentViewModel Form { get; init; } = new();
        public IReadOnlyList<BmuPendingSampleSummaryViewModel> PendingBmus { get; init; } = Array.Empty<BmuPendingSampleSummaryViewModel>();
        public IReadOnlyList<ActiveRiderViewModel> Riders { get; init; } = Array.Empty<ActiveRiderViewModel>();
        public AdminLookupDataViewModel Lookups { get; init; } = new();
        public string? ErrorMessage { get; init; }
    }

    public sealed class TargetDeliveryTimeViewModel
    {
        public Guid Id { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public int TargetMinutes { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveTargetDeliveryTimeViewModel
    {
        public Guid BmuId { get; set; }
        public Guid LaboratoryId { get; set; }
        public int TargetMinutes { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class AutoAssignmentRuleViewModel
    {
        public Guid Id { get; init; }
        public string RiderName { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public string LaboratoryName { get; init; } = string.Empty;
        public int Priority { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveAutoAssignmentRuleViewModel
    {
        public Guid RiderId { get; set; }
        public Guid BmuId { get; set; }
        public Guid LaboratoryId { get; set; }
        public int Priority { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
