using SSC.Application.Features.Dashboards.Shared;
using SSC.Application.Features.Reports.Shared;
using SSC.Application.Features.Tracking;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Reporting
{
    public interface IReportingDashboardService
    {
        Task<Result<DashboardDto>> GetDashboardAsync(
            string dashboardType,
            Guid currentUserId,
            CancellationToken cancellationToken = default);

        Task<Result<PagedResultDto<ReportRowDto>>> GetReportAsync(
            Guid currentUserId,
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<Result<ReportExportDto>> ExportReportAsync(
            Guid currentUserId,
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken = default);

        Task<Result<SampleTrackingDto>> GetSampleTrackingAsync(
            Guid currentUserId,
            SampleTrackingRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
