using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.Assignments.Queries
{
    public sealed record GetProjectManagerAssignmentsQuery
        : IRequest<Result<IReadOnlyList<BmuRiderAssignmentDto>>>;

    public sealed record GetProjectManagerAssignmentDetailsQuery(Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;

    public sealed record GetBmusWithPendingSamplesQuery
        : IRequest<Result<IReadOnlyList<BmuPendingSampleSummaryDto>>>;

    public sealed record GetActiveRidersQuery
        : IRequest<Result<IReadOnlyList<ActiveRiderDto>>>;
}
