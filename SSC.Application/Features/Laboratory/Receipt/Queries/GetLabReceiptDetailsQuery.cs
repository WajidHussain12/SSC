using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Queries
{
    public sealed record GetLabReceiptDetailsQuery(Guid CurrentUserId, Guid AssignmentId)
        : IRequest<Result<LabReceiptDetailsDto>>;
}
