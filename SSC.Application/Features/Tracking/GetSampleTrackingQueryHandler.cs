using MediatR;
using SSC.Application.Interfaces.Reporting;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Tracking
{
    public sealed class GetSampleTrackingQueryHandler
        : IRequestHandler<GetSampleTrackingQuery, Result<SampleTrackingDto>>
    {
        private readonly IReportingDashboardService _service;

        public GetSampleTrackingQueryHandler(IReportingDashboardService service)
        {
            _service = service;
        }

        public Task<Result<SampleTrackingDto>> Handle(
            GetSampleTrackingQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetSampleTrackingAsync(
                request.CurrentUserId,
                request.Request,
                cancellationToken);
        }
    }
}
