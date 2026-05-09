using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Commands
{
    public sealed record ManualLabReceiptConfirmationCommand(
        Guid CurrentUserId,
        Guid AssignmentId,
        ManualLabReceiptConfirmationRequest Request)
        : IRequest<Result<LabReceiptDetailsDto>>;
}
