using MediatR;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.TargetTimes.Queries
{
    public sealed record GetTargetDeliveryTimesQuery
        : IRequest<Result<IReadOnlyList<TargetDeliveryTimeDto>>>;
}
