namespace SSC.Domain.Enums
{
    public enum PickupRequestStatus
    {
        PickupRequested = 1,
        Assigned = 2,
        PickedUp = 3,
        InTransit = 4,
        Delivered = 5,
        LabConfirmed = 6,
        ResultNotified = 7,
        Completed = 8,
        Cancelled = 9,
        IssueReported = 10
    }
}
