using MediatR;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Notifications.Commands
{
    public sealed record RetryNotificationCommand(
        Guid CurrentUserId,
        NotificationChannel Channel,
        Guid NotificationLogId)
        : IRequest<Result<NotificationRetryResultDto>>;
}
