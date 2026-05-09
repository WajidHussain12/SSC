using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Bmu
{
    public interface IPickupRequestService
    {
        Task<Result<PickupRequestDto>> CreateAsync(Guid currentUserId, CreatePickupRequestDto request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PickupRequestDto>>> GetOwnBmuRequestsAsync(Guid currentUserId, PickupRequestFilterDto filter, CancellationToken cancellationToken = default);
        Task<Result<PickupRequestDetailDto>> GetDetailsAsync(Guid currentUserId, Guid pickupRequestId, CancellationToken cancellationToken = default);
        Task<Result<PickupRequestDto>> CancelByBmuAsync(Guid currentUserId, Guid pickupRequestId, CancelPickupRequestDto request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PickupRequestDto>>> GetProjectManagerQueueAsync(Guid currentUserId, PickupRequestFilterDto filter, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<AvailableRiderDto>>> GetAvailableRidersAsync(Guid currentUserId, Guid? bmuId, Guid? labId, bool includeBusy, CancellationToken cancellationToken = default);
        Task<Result<AssignmentResultDto>> AssignAsync(Guid currentUserId, AssignPickupRequestsDto request, CancellationToken cancellationToken = default);
        Task<Result<AssignmentResultDto>> ModifyAssignmentAsync(Guid currentUserId, Guid assignmentId, ModifyPickupAssignmentDto request, CancellationToken cancellationToken = default);
        Task<Result<PickupRequestDto>> CancelByProjectManagerAsync(Guid currentUserId, Guid pickupRequestId, CancelPickupRequestDto request, CancellationToken cancellationToken = default);
        Task<Result<AssignmentResultDto>> CancelAssignmentAsync(Guid currentUserId, Guid assignmentId, CancelPickupRequestDto request, CancellationToken cancellationToken = default);
    }
}
