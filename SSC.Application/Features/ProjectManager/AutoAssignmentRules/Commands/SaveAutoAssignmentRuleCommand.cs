using MediatR;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.AutoAssignmentRules.Commands
{
    public sealed record SaveAutoAssignmentRuleCommand(SaveAutoAssignmentRuleRequest Request)
        : IRequest<Result<AutoAssignmentRuleDto>>;
}
