namespace SSC.Persistence.Options
{
    public sealed class FileStorageSettings
    {
        public const string SectionName = "FileStorageSettings";

        public string RootPath { get; set; } = "uploads";
        public string LabReportsPath { get; set; } = "lab-reports";
        public int MaxFileSizeMb { get; set; } = 10;
        public string[] AllowedExtensions { get; set; } = { ".pdf", ".jpg", ".jpeg", ".png" };
    }
}
