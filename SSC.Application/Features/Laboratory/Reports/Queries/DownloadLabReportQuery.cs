using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Queries
{
    public sealed record DownloadLabReportQuery(Guid CurrentUserId, Guid LabReportId)
        : IRequest<Result<LabReportFileDto>>;
}
