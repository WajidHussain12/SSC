using MediatR;
using SSC.Application.Features.Offline.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Offline.Commands
{
    public sealed record SyncOfflineActionsCommand(Guid CurrentUserId, OfflineSyncRequestDto Request)
        : IRequest<Result<OfflineSyncResponseDto>>;
}
