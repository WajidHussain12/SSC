using MediatR;
using SSC.Application.Features.Laboratory.Receipt.Commands;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Receipt.Handlers.CommandHandlers
{
    public sealed class ScanLabSampleReceiptCommandHandler
        : IRequestHandler<ScanLabSampleReceiptCommand, Result<LabReceiptDetailsDto>>
    {
        private readonly ILaboratoryReceiptService _service;

        public ScanLabSampleReceiptCommandHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<LabReceiptDetailsDto>> Handle(
            ScanLabSampleReceiptCommand request,
            CancellationToken cancellationToken)
        {
            return _service.ScanReceiptAsync(
                request.CurrentUserId,
                request.AssignmentId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class MarkLabReceiptItemConditionCommandHandler
        : IRequestHandler<MarkLabReceiptItemConditionCommand, Result<LabReceiptDetailsDto>>
    {
        private readonly ILaboratoryReceiptService _service;

        public MarkLabReceiptItemConditionCommandHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<LabReceiptDetailsDto>> Handle(
            MarkLabReceiptItemConditionCommand request,
            CancellationToken cancellationToken)
        {
            return _service.MarkItemConditionAsync(
                request.CurrentUserId,
                request.AssignmentId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class ManualLabReceiptConfirmationCommandHandler
        : IRequestHandler<ManualLabReceiptConfirmationCommand, Result<LabReceiptDetailsDto>>
    {
        private readonly ILaboratoryReceiptService _service;

        public ManualLabReceiptConfirmationCommandHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<LabReceiptDetailsDto>> Handle(
            ManualLabReceiptConfirmationCommand request,
            CancellationToken cancellationToken)
        {
            return _service.ManualConfirmAsync(
                request.CurrentUserId,
                request.AssignmentId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class CompleteLabReceiptConfirmationCommandHandler
        : IRequestHandler<CompleteLabReceiptConfirmationCommand, Result<LabReceiptDetailsDto>>
    {
        private readonly ILaboratoryReceiptService _service;

        public CompleteLabReceiptConfirmationCommandHandler(ILaboratoryReceiptService service)
        {
            _service = service;
        }

        public Task<Result<LabReceiptDetailsDto>> Handle(
            CompleteLabReceiptConfirmationCommand request,
            CancellationToken cancellationToken)
        {
            return _service.CompleteReceiptAsync(
                request.CurrentUserId,
                request.AssignmentId,
                request.Request,
                cancellationToken);
        }
    }
}
