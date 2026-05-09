using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.Commands;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Handlers.CommandHandlers
{
    public sealed class CreateSampleRegistrationCommandHandler
        : IRequestHandler<CreateSampleRegistrationCommand, Result<SampleRegistrationDto>>
    {
        private readonly IBmuSampleRegistrationService _service;

        public CreateSampleRegistrationCommandHandler(IBmuSampleRegistrationService service)
        {
            _service = service;
        }

        public Task<Result<SampleRegistrationDto>> Handle(
            CreateSampleRegistrationCommand request,
            CancellationToken cancellationToken)
        {
            return _service.CreateRegistrationAsync(
                request.CurrentUserId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class ValidateBarcodeScanCommandHandler
        : IRequestHandler<ValidateBarcodeScanCommand, Result<SampleBarcodeDto>>
    {
        private readonly IBmuSampleRegistrationService _service;

        public ValidateBarcodeScanCommandHandler(IBmuSampleRegistrationService service)
        {
            _service = service;
        }

        public Task<Result<SampleBarcodeDto>> Handle(
            ValidateBarcodeScanCommand request,
            CancellationToken cancellationToken)
        {
            return _service.ValidateBarcodeScanAsync(
                request.CurrentUserId,
                request.Request,
                cancellationToken);
        }
    }
}
