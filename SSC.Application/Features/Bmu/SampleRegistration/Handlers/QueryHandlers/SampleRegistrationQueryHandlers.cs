using MediatR;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.Features.Bmu.SampleRegistration.Queries;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.SampleRegistration.Handlers.QueryHandlers
{
    public sealed class GetTodaySampleRegistrationsQueryHandler
        : IRequestHandler<GetTodaySampleRegistrationsQuery, Result<IReadOnlyList<SampleRegistrationDto>>>
    {
        private readonly IBmuSampleRegistrationService _service;

        public GetTodaySampleRegistrationsQueryHandler(IBmuSampleRegistrationService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<SampleRegistrationDto>>> Handle(
            GetTodaySampleRegistrationsQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetTodayRegistrationsAsync(request.CurrentUserId, cancellationToken);
        }
    }

    public sealed class GetSampleRegistrationDetailsQueryHandler
        : IRequestHandler<GetSampleRegistrationDetailsQuery, Result<SampleRegistrationDto>>
    {
        private readonly IBmuSampleRegistrationService _service;

        public GetSampleRegistrationDetailsQueryHandler(IBmuSampleRegistrationService service)
        {
            _service = service;
        }

        public Task<Result<SampleRegistrationDto>> Handle(
            GetSampleRegistrationDetailsQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetRegistrationDetailsAsync(
                request.CurrentUserId,
                request.SampleTicketId,
                cancellationToken);
        }
    }

    public sealed class GetBmuTestTypesQueryHandler
        : IRequestHandler<GetBmuTestTypesQuery, Result<IReadOnlyList<TestTypeDto>>>
    {
        private readonly IBmuSampleRegistrationService _service;

        public GetBmuTestTypesQueryHandler(IBmuSampleRegistrationService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<TestTypeDto>>> Handle(
            GetBmuTestTypesQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetTestTypesAsync(cancellationToken);
        }
    }
}
