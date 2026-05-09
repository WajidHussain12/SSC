using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Commands
{
    public sealed record MarkLabReceiptItemConditionCommand(
        Guid CurrentUserId,
        Guid AssignmentId,
        MarkLabReceiptItemConditionRequest Request)
        : IRequest<Result<LabReceiptDetailsDto>>;
}
