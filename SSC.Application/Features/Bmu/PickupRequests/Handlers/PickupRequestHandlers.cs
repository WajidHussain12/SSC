using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.Commands;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.Bmu.PickupRequests.Queries;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Bmu.PickupRequests.Handlers
{
    public sealed class CreatePickupRequestCommandHandler
        : IRequestHandler<CreatePickupRequestCommand, Result<PickupRequestDto>>
    {
        private readonly IPickupRequestService _service;

        public CreatePickupRequestCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<PickupRequestDto>> Handle(CreatePickupRequestCommand request, CancellationToken cancellationToken) =>
            _service.CreateAsync(request.CurrentUserId, request.Request, cancellationToken);
    }

    public sealed class CancelPickupRequestCommandHandler
        : IRequestHandler<CancelPickupRequestCommand, Result<PickupRequestDto>>
    {
        private readonly IPickupRequestService _service;

        public CancelPickupRequestCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<PickupRequestDto>> Handle(CancelPickupRequestCommand request, CancellationToken cancellationToken) =>
            _service.CancelByBmuAsync(request.CurrentUserId, request.PickupRequestId, request.Request, cancellationToken);
    }

    public sealed class GetBmuPickupRequestsQueryHandler
        : IRequestHandler<GetBmuPickupRequestsQuery, Result<IReadOnlyList<PickupRequestDto>>>
    {
        private readonly IPickupRequestService _service;

        public GetBmuPickupRequestsQueryHandler(IPickupRequestService service) => _service = service;

        public Task<Result<IReadOnlyList<PickupRequestDto>>> Handle(GetBmuPickupRequestsQuery request, CancellationToken cancellationToken) =>
            _service.GetOwnBmuRequestsAsync(request.CurrentUserId, request.Filter, cancellationToken);
    }

    public sealed class GetPickupRequestDetailQueryHandler
        : IRequestHandler<GetPickupRequestDetailQuery, Result<PickupRequestDetailDto>>
    {
        private readonly IPickupRequestService _service;

        public GetPickupRequestDetailQueryHandler(IPickupRequestService service) => _service = service;

        public Task<Result<PickupRequestDetailDto>> Handle(GetPickupRequestDetailQuery request, CancellationToken cancellationToken) =>
            _service.GetDetailsAsync(request.CurrentUserId, request.PickupRequestId, cancellationToken);
    }
}
