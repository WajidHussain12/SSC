namespace SSC.Domain.Enums
{
    public enum BmuRiderAssignmentStatus
    {
        Assigned = 1,
        StartedPickup = 2,
        AtBmu = 3,
        PickupScanning = 4,
        PickupCompleted = 5,
        DepartedToLab = 6,
        ArrivedAtLab = 7,
        LabConfirmationInProgress = 8,
        LabConfirmed = 9,
        Completed = 10,
        Cancelled = 11,
        PickupRequested = 12,
        PickedUp = 13,
        InTransit = 14,
        Delivered = 15,
        ResultNotified = 16,
        IssueReported = 17,
        EmergencyModified = 18
    }
}
