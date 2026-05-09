using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Queries
{
    public sealed record GetSampleRegistrationDetailsQuery(Guid CurrentUserId, Guid SampleTicketId)
        : IRequest<Result<SampleRegistrationDto>>;
}
