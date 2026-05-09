using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Commands
{
    public sealed record CompleteLabReportTaskCommand(Guid CurrentUserId, CompleteLabReportTaskRequest Request)
        : IRequest<Result<LabReportDetailsDto>>;
}
