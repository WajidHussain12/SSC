namespace SSC.Domain.Enums
{
    public enum LabReceivingStatus
    {
        Pending = 1,
        InProgress = 2,
        PartiallyReceived = 3,
        Received = 4,
        CompletedWithIssues = 5,
        Rejected = 6
    }
}
