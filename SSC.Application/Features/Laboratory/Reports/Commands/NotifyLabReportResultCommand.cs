using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Commands
{
    public sealed record NotifyLabReportResultCommand(Guid CurrentUserId, NotifyLabReportResultRequest Request)
        : IRequest<Result<LabReportNotificationSummaryDto>>;
}
