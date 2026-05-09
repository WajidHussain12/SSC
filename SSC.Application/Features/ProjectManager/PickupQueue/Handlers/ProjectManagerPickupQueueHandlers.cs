using MediatR;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.Commands;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.Queries;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.PickupQueue.Handlers
{
    public sealed class GetProjectManagerPickupQueueQueryHandler
        : IRequestHandler<GetProjectManagerPickupQueueQuery, Result<IReadOnlyList<PickupRequestDto>>>
    {
        private readonly IPickupRequestService _service;

        public GetProjectManagerPickupQueueQueryHandler(IPickupRequestService service) => _service = service;

        public Task<Result<IReadOnlyList<PickupRequestDto>>> Handle(GetProjectManagerPickupQueueQuery request, CancellationToken cancellationToken) =>
            _service.GetProjectManagerQueueAsync(request.CurrentUserId, request.Filter, cancellationToken);
    }

    public sealed class GetProjectManagerPickupRequestDetailQueryHandler
        : IRequestHandler<GetProjectManagerPickupRequestDetailQuery, Result<PickupRequestDetailDto>>
    {
        private readonly IPickupRequestService _service;

        public GetProjectManagerPickupRequestDetailQueryHandler(IPickupRequestService service) => _service = service;

        public Task<Result<PickupRequestDetailDto>> Handle(GetProjectManagerPickupRequestDetailQuery request, CancellationToken cancellationToken) =>
            _service.GetDetailsAsync(request.CurrentUserId, request.PickupRequestId, cancellationToken);
    }

    public sealed class GetAvailableRidersForQueueQueryHandler
        : IRequestHandler<GetAvailableRidersForQueueQuery, Result<IReadOnlyList<AvailableRiderDto>>>
    {
        private readonly IPickupRequestService _service;

        public GetAvailableRidersForQueueQueryHandler(IPickupRequestService service) => _service = service;

        public Task<Result<IReadOnlyList<AvailableRiderDto>>> Handle(GetAvailableRidersForQueueQuery request, CancellationToken cancellationToken) =>
            _service.GetAvailableRidersAsync(request.CurrentUserId, request.BmuId, request.LabId, request.IncludeBusy, cancellationToken);
    }

    public sealed class AssignPickupRequestsCommandHandler
        : IRequestHandler<AssignPickupRequestsCommand, Result<AssignmentResultDto>>
    {
        private readonly IPickupRequestService _service;

        public AssignPickupRequestsCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<AssignmentResultDto>> Handle(AssignPickupRequestsCommand request, CancellationToken cancellationToken) =>
            _service.AssignAsync(request.CurrentUserId, request.Request, cancellationToken);
    }

    public sealed class ModifyPickupAssignmentCommandHandler
        : IRequestHandler<ModifyPickupAssignmentCommand, Result<AssignmentResultDto>>
    {
        private readonly IPickupRequestService _service;

        public ModifyPickupAssignmentCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<AssignmentResultDto>> Handle(ModifyPickupAssignmentCommand request, CancellationToken cancellationToken) =>
            _service.ModifyAssignmentAsync(request.CurrentUserId, request.AssignmentId, request.Request, cancellationToken);
    }

    public sealed class CancelProjectManagerPickupRequestCommandHandler
        : IRequestHandler<CancelProjectManagerPickupRequestCommand, Result<PickupRequestDto>>
    {
        private readonly IPickupRequestService _service;

        public CancelProjectManagerPickupRequestCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<PickupRequestDto>> Handle(CancelProjectManagerPickupRequestCommand request, CancellationToken cancellationToken) =>
            _service.CancelByProjectManagerAsync(request.CurrentUserId, request.PickupRequestId, request.Request, cancellationToken);
    }

    public sealed class CancelProjectManagerAssignmentCommandHandler
        : IRequestHandler<CancelProjectManagerAssignmentCommand, Result<AssignmentResultDto>>
    {
        private readonly IPickupRequestService _service;

        public CancelProjectManagerAssignmentCommandHandler(IPickupRequestService service) => _service = service;

        public Task<Result<AssignmentResultDto>> Handle(CancelProjectManagerAssignmentCommand request, CancellationToken cancellationToken) =>
            _service.CancelAssignmentAsync(request.CurrentUserId, request.AssignmentId, request.Request, cancellationToken);
    }
}
