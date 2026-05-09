using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Commands
{
    public sealed record UploadLabReportCommand(Guid CurrentUserId, UploadLabReportFileRequest Request)
        : IRequest<Result<LabReportDetailsDto>>;
}
