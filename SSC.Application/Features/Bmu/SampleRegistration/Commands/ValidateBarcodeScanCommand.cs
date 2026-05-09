using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Commands
{
    public sealed record ValidateBarcodeScanCommand(Guid CurrentUserId, BarcodeScanValidationRequest Request)
        : IRequest<Result<SampleBarcodeDto>>;
}
