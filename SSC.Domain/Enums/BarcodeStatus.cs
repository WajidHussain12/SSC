namespace SSC.Domain.Enums
{
    public enum BarcodeStatus
    {
        Available = 1,
        AssignedToPatient = 2,
        PickedUpByRider = 3,
        InTransitToLab = 4,
        ReceivedAtLab = 5,
        Missing = 6,
        Damaged = 7,
        Rejected = 8,
        Closed = 9,
        PickupRequested = 10,
        Assigned = 11,
        PickedUp = 12,
        Delivered = 13,
        LabConfirmed = 14,
        ResultNotified = 15,
        Completed = 16,
        Leaked = 17,
        Broken = 18,
        OtherIssue = 19
    }
}
