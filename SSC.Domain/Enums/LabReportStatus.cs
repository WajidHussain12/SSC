namespace SSC.Domain.Enums
{
    public enum LabReportStatus
    {
        Pending = 1,
        Processing = 2,
        Ready = 3,
        Uploaded = 4,
        SentToPatient = 5,
        ReplacedBySuperAdmin = 6,
        Closed = 7
    }
}
