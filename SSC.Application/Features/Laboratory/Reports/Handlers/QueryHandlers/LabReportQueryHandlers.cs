using MediatR;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Features.Laboratory.Reports.Queries;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Laboratory.Reports.Handlers.QueryHandlers
{
    public sealed class GetLabReportWorklistQueryHandler
        : IRequestHandler<GetLabReportWorklistQuery, Result<IReadOnlyList<LabReportWorklistItemDto>>>
    {
        private readonly ILabReportService _service;

        public GetLabReportWorklistQueryHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<LabReportWorklistItemDto>>> Handle(GetLabReportWorklistQuery request, CancellationToken cancellationToken)
        {
            return _service.GetWorklistAsync(request.CurrentUserId, cancellationToken);
        }
    }

    public sealed class GetLabReportDetailsQueryHandler
        : IRequestHandler<GetLabReportDetailsQuery, Result<LabReportDetailsDto>>
    {
        private readonly ILabReportService _service;

        public GetLabReportDetailsQueryHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportDetailsDto>> Handle(GetLabReportDetailsQuery request, CancellationToken cancellationToken)
        {
            return _service.GetDetailsAsync(request.CurrentUserId, request.LabReportId, cancellationToken);
        }
    }

    public sealed class DownloadLabReportQueryHandler
        : IRequestHandler<DownloadLabReportQuery, Result<LabReportFileDto>>
    {
        private readonly ILabReportService _service;

        public DownloadLabReportQueryHandler(ILabReportService service)
        {
            _service = service;
        }

        public Task<Result<LabReportFileDto>> Handle(DownloadLabReportQuery request, CancellationToken cancellationToken)
        {
            return _service.DownloadAsync(request.CurrentUserId, request.LabReportId, cancellationToken);
        }
    }
}
