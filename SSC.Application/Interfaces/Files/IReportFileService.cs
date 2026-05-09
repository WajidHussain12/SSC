using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Files
{
    public interface IReportFileService
    {
        Task<Result<StoredReportFileDto>> StoreLabReportAsync(
            Stream content,
            string originalFileName,
            string contentType,
            long fileSize,
            CancellationToken cancellationToken = default);

        Task<Result<LabReportFileDto>> ReadLabReportAsync(
            string relativePath,
            string downloadFileName,
            string contentType,
            CancellationToken cancellationToken = default);
    }
}
