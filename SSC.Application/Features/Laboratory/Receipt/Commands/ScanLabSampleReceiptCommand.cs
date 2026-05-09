using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Commands
{
    public sealed record ScanLabSampleReceiptCommand(
        Guid CurrentUserId,
        Guid AssignmentId,
        ScanLabSampleReceiptRequest Request)
        : IRequest<Result<LabReceiptDetailsDto>>;
}
