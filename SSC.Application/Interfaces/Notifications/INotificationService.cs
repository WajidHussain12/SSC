using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;

namespace SSC.Application.Interfaces.Notifications
{
    public interface INotificationService
    {
        Task<LabReportNotificationSummaryDto> QueueReportFinalizedNotificationsAsync(
            LabReport report,
            LabReportUpload upload,
            CancellationToken cancellationToken = default);

        Task<LabReportNotificationSummaryDto> QueueResultReadyNotificationsAsync(
            LabReport report,
            CancellationToken cancellationToken = default);

        Task<LabReportNotificationSummaryDto> ProcessReportNotificationLogsAsync(
            Guid labReportId,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<NotificationLogDto>>> GetReportNotificationsAsync(
            Guid currentUserId,
            Guid labReportId,
            CancellationToken cancellationToken = default);

        Task<Result<NotificationRetryResultDto>> RetryNotificationAsync(
            Guid currentUserId,
            Guid notificationLogId,
            NotificationChannel channel,
            CancellationToken cancellationToken = default);
    }
}
