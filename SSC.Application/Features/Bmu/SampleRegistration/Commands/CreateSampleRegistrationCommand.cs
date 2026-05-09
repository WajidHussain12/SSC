using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Commands
{
    public sealed record CreateSampleRegistrationCommand(Guid CurrentUserId, CreateSampleRegistrationRequest Request)
        : IRequest<Result<SampleRegistrationDto>>;
}
