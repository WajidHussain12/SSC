using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.Rider.Pickup.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Rider
{
    public interface IRiderPickupService
    {
        Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> GetMyAssignmentsAsync(Guid riderUserId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> GetMyAssignmentDetailsAsync(Guid riderUserId, Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> StartPickupAsync(Guid riderUserId, Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> ScanPickupBarcodeAsync(Guid riderUserId, Guid assignmentId, RiderBarcodeScanRequest request, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> CompletePickupAsync(Guid riderUserId, Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> DepartToLabAsync(Guid riderUserId, Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> ArrivedAtLabAsync(Guid riderUserId, Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> MarkDeliveredAsync(Guid riderUserId, Guid assignmentId, RiderWorkflowActionRequest request, CancellationToken cancellationToken = default);
    }
}
