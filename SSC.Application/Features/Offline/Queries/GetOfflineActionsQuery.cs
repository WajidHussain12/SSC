using MediatR;
using SSC.Application.Features.Offline.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Offline.Queries
{
    public sealed record GetOfflineActionsQuery(Guid CurrentUserId, OfflineActionMonitorFilterDto Filter)
        : IRequest<Result<IReadOnlyList<OfflineActionMonitorDto>>>;
}
