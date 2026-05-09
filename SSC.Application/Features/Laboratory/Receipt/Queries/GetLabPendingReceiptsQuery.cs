using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Queries
{
    public sealed record GetLabPendingReceiptsQuery(Guid CurrentUserId)
        : IRequest<Result<IReadOnlyList<LabReceiptSummaryDto>>>;
}
