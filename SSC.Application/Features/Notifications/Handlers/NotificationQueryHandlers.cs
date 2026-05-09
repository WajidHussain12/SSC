using MediatR;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.Features.Notifications.Queries;
using SSC.Application.Interfaces.Notifications;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Notifications.Handlers
{
    public sealed class GetReportNotificationsQueryHandler
        : IRequestHandler<GetReportNotificationsQuery, Result<IReadOnlyList<NotificationLogDto>>>
    {
        private readonly INotificationService _notificationService;

        public GetReportNotificationsQueryHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public Task<Result<IReadOnlyList<NotificationLogDto>>> Handle(
            GetReportNotificationsQuery request,
            CancellationToken cancellationToken)
        {
            return _notificationService.GetReportNotificationsAsync(
                request.CurrentUserId,
                request.LabReportId,
                cancellationToken);
        }
    }
}
