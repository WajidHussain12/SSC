namespace SSC.Domain.Enums
{
    public enum SampleStatus
    {
        Registered = 1,
        SampleCollected = 2,
        PendingPickup = 3,
        AssignedToRider = 4,
        RiderPickupScanned = 5,
        PickupCompleted = 6,
        InTransitToLab = 7,
        ArrivedAtLab = 8,
        DeliveredToLabByRider = 9,
        ReceivedByLab = 10,
        LabProcessing = 11,
        ReportReady = 12,
        ReportUploaded = 13,
        Closed = 14,
        PickupRequested = 15,
        Assigned = 16,
        PickedUp = 17,
        InTransit = 18,
        Delivered = 19,
        LabConfirmed = 20,
        ResultNotified = 21,
        Completed = 22,
        Cancelled = 23,
        IssueReported = 24,
        Damaged = 25,
        Leaked = 26,
        Rejected = 27,
        Missing = 28,
        Broken = 29,
        OtherIssue = 30
    }
}
