using MediatR;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.AutoAssignmentRules.Queries
{
    public sealed record GetAutoAssignmentRulesQuery
        : IRequest<Result<IReadOnlyList<AutoAssignmentRuleDto>>>;
}
