using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Laboratory
{
    public interface ILabReportService
    {
        Task<Result<IReadOnlyList<LabReportWorklistItemDto>>> GetWorklistAsync(Guid currentUserId, CancellationToken cancellationToken = default);
        Task<Result<LabReportDetailsDto>> GetDetailsAsync(Guid currentUserId, Guid labReportId, CancellationToken cancellationToken = default);
        Task<Result<LabReportDetailsDto>> MarkReadyAsync(Guid currentUserId, MarkLabReportReadyRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabReportDetailsDto>> UploadAsync(Guid currentUserId, UploadLabReportFileRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabReportNotificationSummaryDto>> FinalizeAsync(Guid currentUserId, FinalizeLabReportRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabReportNotificationSummaryDto>> NotifyResultAsync(Guid currentUserId, NotifyLabReportResultRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabReportDetailsDto>> CompleteTaskAsync(Guid currentUserId, CompleteLabReportTaskRequest request, CancellationToken cancellationToken = default);
        Task<Result<LabReportFileDto>> DownloadAsync(Guid currentUserId, Guid labReportId, CancellationToken cancellationToken = default);
    }
}
