using SSC.Application.Features.Offline.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Offline
{
    public interface IOfflineSyncService
    {
        Task<Result<OfflineSyncResponseDto>> SyncAsync(
            Guid currentUserId,
            OfflineSyncRequestDto request,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<OfflineActionMonitorDto>>> GetActionsAsync(
            Guid currentUserId,
            OfflineActionMonitorFilterDto filter,
            CancellationToken cancellationToken = default);
    }
}
