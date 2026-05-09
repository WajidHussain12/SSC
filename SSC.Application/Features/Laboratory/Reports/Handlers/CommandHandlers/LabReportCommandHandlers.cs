using MediatR;
using SSC.Application.Features.Laboratory.Reports.Commands;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Handlers.CommandHandlers
{
    public sealed class MarkLabReportReadyCommandHandler
        : IRequestHandler<MarkLabReportReadyCommand, Result<LabReportDetailsDto>>
    {
        private readonly ILabReportService _service;

        public MarkLabReportReadyCommandHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportDetailsDto>> Handle(MarkLabReportReadyCommand request, CancellationToken cancellationToken)
        {
            return _service.MarkReadyAsync(request.CurrentUserId, request.Request, cancellationToken);
        }
    }

    public sealed class UploadLabReportCommandHandler
        : IRequestHandler<UploadLabReportCommand, Result<LabReportDetailsDto>>
    {
        private readonly ILabReportService _service;

        public UploadLabReportCommandHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportDetailsDto>> Handle(UploadLabReportCommand request, CancellationToken cancellationToken)
        {
            return _service.UploadAsync(request.CurrentUserId, request.Request, cancellationToken);
        }
    }

    public sealed class FinalizeLabReportCommandHandler
        : IRequestHandler<FinalizeLabReportCommand, Result<LabReportNotificationSummaryDto>>
    {
        private readonly ILabReportService _service;

        public FinalizeLabReportCommandHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportNotificationSummaryDto>> Handle(FinalizeLabReportCommand request, CancellationToken cancellationToken)
        {
            return _service.FinalizeAsync(request.CurrentUserId, request.Request, cancellationToken);
        }
    }

    public sealed class NotifyLabReportResultCommandHandler
        : IRequestHandler<NotifyLabReportResultCommand, Result<LabReportNotificationSummaryDto>>
    {
        private readonly ILabReportService _service;

        public NotifyLabReportResultCommandHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportNotificationSummaryDto>> Handle(
            NotifyLabReportResultCommand request,
            CancellationToken cancellationToken)
        {
            return _service.NotifyResultAsync(request.CurrentUserId, request.Request, cancellationToken);
        }
    }

    public sealed class CompleteLabReportTaskCommandHandler
        : IRequestHandler<CompleteLabReportTaskCommand, Result<LabReportDetailsDto>>
    {
        private readonly ILabReportService _service;

        public CompleteLabReportTaskCommandHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportDetailsDto>> Handle(
            CompleteLabReportTaskCommand request,
            CancellationToken cancellationToken)
        {
            return _service.CompleteTaskAsync(request.CurrentUserId, request.Request, cancellationToken);
        }
    }
}
