namespace SSC.Domain.Enums
{
    public enum JourneyStatus
    {
        NotStarted = 1,
        GoingToBmu = 2,
        AtBmu = 3,
        DepartedToLab = 4,
        ArrivedAtLab = 5,
        LabConfirmed = 6,
        Completed = 7,
        Cancelled = 8
    }
}
