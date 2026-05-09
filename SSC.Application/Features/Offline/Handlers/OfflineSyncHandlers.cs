using MediatR;
using SSC.Application.Features.Offline.Commands;
using SSC.Application.Features.Offline.DTOs;
using SSC.Application.Features.Offline.Queries;
using SSC.Application.Interfaces.Offline;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Offline.Handlers
{
    public sealed class OfflineSyncHandlers :
        IRequestHandler<SyncOfflineActionsCommand, Result<OfflineSyncResponseDto>>,
        IRequestHandler<GetOfflineActionsQuery, Result<IReadOnlyList<OfflineActionMonitorDto>>>
    {
        private readonly IOfflineSyncService _service;

        public OfflineSyncHandlers(IOfflineSyncService service)
        {
            _service = service;
        }

        public Task<Result<OfflineSyncResponseDto>> Handle(
            SyncOfflineActionsCommand request,
            CancellationToken cancellationToken) =>
            _service.SyncAsync(request.CurrentUserId, request.Request, cancellationToken);

        public Task<Result<IReadOnlyList<OfflineActionMonitorDto>>> Handle(
            GetOfflineActionsQuery request,
            CancellationToken cancellationToken) =>
            _service.GetActionsAsync(request.CurrentUserId, request.Filter, cancellationToken);
    }
}
