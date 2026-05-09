using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Commands
{
    public sealed record MarkLabReportReadyCommand(Guid CurrentUserId, MarkLabReportReadyRequest Request)
        : IRequest<Result<LabReportDetailsDto>>;
}
