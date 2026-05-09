using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Queries
{
    public sealed record GetLabReportWorklistQuery(Guid CurrentUserId)
        : IRequest<Result<IReadOnlyList<LabReportWorklistItemDto>>>;
}
