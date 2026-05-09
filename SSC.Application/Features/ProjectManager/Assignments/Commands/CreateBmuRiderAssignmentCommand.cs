using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.Assignments.Commands
{
    public sealed record CreateBmuRiderAssignmentCommand(Guid ProjectManagerUserId, CreateBmuRiderAssignmentRequest Request)
        : IRequest<Result<BmuRiderAssignmentDto>>;
}
