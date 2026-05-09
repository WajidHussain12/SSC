namespace SSC.Persistence.Options
{
    public sealed class SeedSettings
    {
        public const string SectionName = "SeedSettings";

        public bool RunOnStartup { get; set; }

        public string? AdminEmail { get; set; }

        public string? AdminPassword { get; set; }

        public string AdminFullName { get; set; } = "System Administrator";
    }
}
