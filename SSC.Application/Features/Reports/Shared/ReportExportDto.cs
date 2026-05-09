namespace SSC.Application.Features.Reports.Shared
{
    public sealed class ReportExportDto
    {
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = "text/csv";
        public byte[] Content { get; init; } = Array.Empty<byte>();
        public int RowCount { get; init; }
    }
}
