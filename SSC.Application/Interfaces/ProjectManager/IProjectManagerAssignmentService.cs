using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.ProjectManager
{
    public interface IProjectManagerAssignmentService
    {
        Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> GetAssignmentsAsync(CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> GetAssignmentDetailsAsync(Guid assignmentId, CancellationToken cancellationToken = default);
        Task<Result<BmuRiderAssignmentDto>> CreateAssignmentAsync(Guid projectManagerUserId, CreateBmuRiderAssignmentRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BmuPendingSampleSummaryDto>>> GetBmusWithPendingSamplesAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<ActiveRiderDto>>> GetActiveRidersAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<TargetDeliveryTimeDto>>> GetTargetTimesAsync(CancellationToken cancellationToken = default);
        Task<Result<TargetDeliveryTimeDto>> SaveTargetTimeAsync(SaveTargetDeliveryTimeRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<AutoAssignmentRuleDto>>> GetAutoAssignmentRulesAsync(CancellationToken cancellationToken = default);
        Task<Result<AutoAssignmentRuleDto>> SaveAutoAssignmentRuleAsync(SaveAutoAssignmentRuleRequest request, CancellationToken cancellationToken = default);
    }
}
