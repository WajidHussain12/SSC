using MediatR;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.TargetTimes.Commands
{
    public sealed record SaveTargetDeliveryTimeCommand(SaveTargetDeliveryTimeRequest Request)
        : IRequest<Result<TargetDeliveryTimeDto>>;
}
