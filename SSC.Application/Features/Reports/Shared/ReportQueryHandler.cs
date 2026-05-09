using MediatR;
using SSC.Application.Interfaces.Reporting;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Reports.Shared
{
    public sealed class GetReportQueryHandler
        : IRequestHandler<GetReportQuery, Result<PagedResultDto<ReportRowDto>>>
    {
        private readonly IReportingDashboardService _service;

        public GetReportQueryHandler(IReportingDashboardService service)
        {
            _service = service;
        }

        public Task<Result<PagedResultDto<ReportRowDto>>> Handle(
            GetReportQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetReportAsync(
                request.CurrentUserId,
                request.ReportType,
                request.Filter,
                cancellationToken);
        }
    }

    public sealed class ExportReportQueryHandler
        : IRequestHandler<ExportReportQuery, Result<ReportExportDto>>
    {
        private readonly IReportingDashboardService _service;

        public ExportReportQueryHandler(IReportingDashboardService service)
        {
            _service = service;
        }

        public Task<Result<ReportExportDto>> Handle(
            ExportReportQuery request,
            CancellationToken cancellationToken)
        {
            return _service.ExportReportAsync(
                request.CurrentUserId,
                request.ReportType,
                request.Filter,
                cancellationToken);
        }
    }
}
