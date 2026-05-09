namespace SSC.Domain.Constants
{
    public static class SystemRoles
    {
        public const string Admin = "Admin";
        public const string ProjectManager = "Project Manager";
        public const string BmuAdmin = "BMU Admin";
        public const string BmuStaff = "BMU Staff";
        public const string Rider = "Rider";
        public const string LabStaff = "Lab Staff";

        public static readonly string[] All =
        {
            Admin,
            ProjectManager,
            BmuAdmin,
            BmuStaff,
            Rider,
            LabStaff
        };
    }
}
