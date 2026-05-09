using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Commands
{
    public sealed record CompleteLabReceiptConfirmationCommand(
        Guid CurrentUserId,
        Guid AssignmentId,
        DTOs.CompleteLabReceiptRequest? Request = null)
        : IRequest<Result<LabReceiptDetailsDto>>;
}
