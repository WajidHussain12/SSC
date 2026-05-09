using MediatR;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Reports.Shared
{
    public sealed record GetReportQuery(Guid CurrentUserId, string ReportType, ReportFilterDto Filter)
        : IRequest<Result<PagedResultDto<ReportRowDto>>>;
}
