using MediatR;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.Features.Laboratory.Receipt.Queries;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Handlers.QueryHandlers
{
    public sealed class GetLabPendingReceiptsQueryHandler
        : IRequestHandler<GetLabPendingReceiptsQuery, Result<IReadOnlyList<LabReceiptSummaryDto>>>
    {
        private readonly ILaboratoryReceiptService _service;

        public GetLabPendingReceiptsQueryHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<LabReceiptSummaryDto>>> Handle(
            GetLabPendingReceiptsQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetPendingReceiptsAsync(request.CurrentUserId, cancellationToken);
        }
    }

    public sealed class GetLabReceiptDetailsQueryHandler
        : IRequestHandler<GetLabReceiptDetailsQuery, Result<LabReceiptDetailsDto>>
    {
        private readonly ILaboratoryReceiptService _service;

        public GetLabReceiptDetailsQueryHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<LabReceiptDetailsDto>> Handle(
            GetLabReceiptDetailsQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetReceiptDetailsAsync(
                request.CurrentUserId,
                request.AssignmentId,
                cancellationToken);
        }
    }
}
