using MediatR;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Notifications.Queries
{
    public sealed record GetReportNotificationsQuery(Guid CurrentUserId, Guid LabReportId)
        : IRequest<Result<IReadOnlyList<NotificationLogDto>>>;
}
