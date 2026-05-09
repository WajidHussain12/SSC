using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Rider.Assignments.Queries
{
    public sealed record GetMyRiderAssignmentsQuery(Guid RiderUserId)
        : IRequest<Result<IReadOnlyList<BmuRiderAssignmentDto>>>;

    public sealed record GetMyRiderAssignmentDetailsQuery(Guid RiderUserId, Guid AssignmentId)
        : IRequest<Result<BmuRiderAssignmentDto>>;
}
