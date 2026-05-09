using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.Rider.Assignments.Commands;
using SSC.Application.Features.Rider.Assignments.Queries;
using SSC.Application.Interfaces.Rider;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Rider.Assignments.Handlers
{
    public sealed class RiderAssignmentHandlers :
        IRequestHandler<GetMyRiderAssignmentsQuery, Result<IReadOnlyList<BmuRiderAssignmentDto>>>,
        IRequestHandler<GetMyRiderAssignmentDetailsQuery, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<StartPickupCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<ScanPickupBarcodeCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<CompletePickupCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<DepartToLabCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<ArrivedAtLabCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<MarkDeliveredCommand, Result<BmuRiderAssignmentDto>>
    {
        private readonly IRiderPickupService _service;

        public RiderAssignmentHandlers(IRiderPickupService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> Handle(GetMyRiderAssignmentsQuery request, CancellationToken cancellationToken) =>
            _service.GetMyAssignmentsAsync(request.RiderUserId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(GetMyRiderAssignmentDetailsQuery request, CancellationToken cancellationToken) =>
            _service.GetMyAssignmentDetailsAsync(request.RiderUserId, request.AssignmentId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(StartPickupCommand request, CancellationToken cancellationToken) =>
            _service.StartPickupAsync(request.RiderUserId, request.AssignmentId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(ScanPickupBarcodeCommand request, CancellationToken cancellationToken) =>
            _service.ScanPickupBarcodeAsync(request.RiderUserId, request.AssignmentId, request.Request, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(CompletePickupCommand request, CancellationToken cancellationToken) =>
            _service.CompletePickupAsync(request.RiderUserId, request.AssignmentId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(DepartToLabCommand request, CancellationToken cancellationToken) =>
            _service.DepartToLabAsync(request.RiderUserId, request.AssignmentId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(ArrivedAtLabCommand request, CancellationToken cancellationToken) =>
            _service.ArrivedAtLabAsync(request.RiderUserId, request.AssignmentId, cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(MarkDeliveredCommand request, CancellationToken cancellationToken) =>
            _service.MarkDeliveredAsync(request.RiderUserId, request.AssignmentId, request.Request, cancellationToken);
    }
}
