using MediatR;
using SSC.Application.Features.Notifications.Commands;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.Interfaces.Notifications;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Notifications.Handlers
{
    public sealed class RetryNotificationCommandHandler
        : IRequestHandler<RetryNotificationCommand, Result<NotificationRetryResultDto>>
    {
        private readonly INotificationService _notificationService;

        public RetryNotificationCommandHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public Task<Result<NotificationRetryResultDto>> Handle(
            RetryNotificationCommand request,
            CancellationToken cancellationToken)
        {
            return _notificationService.RetryNotificationAsync(
                request.CurrentUserId,
                request.NotificationLogId,
                request.Channel,
                cancellationToken);
        }
    }
}
