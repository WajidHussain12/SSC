using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Queries
{
    public sealed record GetTodaySampleRegistrationsQuery(Guid CurrentUserId)
        : IRequest<Result<IReadOnlyList<SampleRegistrationDto>>>;
}
