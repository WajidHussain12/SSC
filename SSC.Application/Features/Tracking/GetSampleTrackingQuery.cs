using MediatR;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Tracking
{
    public sealed record GetSampleTrackingQuery(Guid CurrentUserId, SampleTrackingRequestDto Request)
        : IRequest<Result<SampleTrackingDto>>;
}
