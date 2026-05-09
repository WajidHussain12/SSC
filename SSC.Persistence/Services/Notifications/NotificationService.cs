using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Features.Notifications.DTOs;
using SSC.Application.Interfaces.Notifications;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.Options;

namespace SSC.Persistence.Services.Notifications
{
    public sealed class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISmsService _smsService;
        private readonly IWhatsAppService _whatsAppService;
        private readonly NotificationSettings _settings;

        public NotificationService(
            ApplicationDbContext context,
            ISmsService smsService,
            IWhatsAppService whatsAppService,
            IOptions<NotificationSettings> options)
        {
            _context = context;
            _smsService = smsService;
            _whatsAppService = whatsAppService;
            _settings = options.Value;
        }

        public async Task<LabReportNotificationSummaryDto> QueueReportFinalizedNotificationsAsync(
            LabReport report,
            LabReportUpload upload,
            CancellationToken cancellationToken = default)
        {
            var patient = report.Patient;
            var ticket = report.SampleTicket;
            var replacements = BuildTemplateReplacements(report, upload);

            var smsMessage = await RenderTemplateAsync(
                NotificationType.ReportReady,
                NotificationChannel.Sms,
                "Your lab report for ticket {TicketNumber} is ready. Please contact your BMU/Lab for details.",
                replacements,
                cancellationToken);

            var whatsAppMessage = await RenderTemplateAsync(
                NotificationType.ReportPdf,
                NotificationChannel.WhatsAppPdf,
                "Your lab report for ticket {TicketNumber} is ready. Report link: {ReportLink}",
                replacements,
                cancellationToken);

            var smsStatus = _settings.SmsEnabled ? NotificationStatus.Pending : NotificationStatus.Skipped;
            var whatsAppStatus = _settings.WhatsAppEnabled ? NotificationStatus.Pending : NotificationStatus.Skipped;

            _context.SmsNotificationLogs.Add(new SmsNotificationLog
            {
                PatientId = patient.Id,
                SampleTicketId = ticket.Id,
                LabReportId = report.Id,
                Recipient = patient.ContactNumber,
                Message = smsMessage,
                Type = NotificationType.ReportReady,
                Channel = NotificationChannel.Sms,
                Status = smsStatus,
                ProviderResponse = _settings.SmsEnabled ? null : "SMS provider disabled."
            });

            _context.WhatsAppNotificationLogs.Add(new WhatsAppNotificationLog
            {
                PatientId = patient.Id,
                SampleTicketId = ticket.Id,
                LabReportId = report.Id,
                Recipient = string.IsNullOrWhiteSpace(patient.WhatsAppNumber)
                    ? patient.ContactNumber
                    : patient.WhatsAppNumber,
                Message = whatsAppMessage,
                AttachmentPath = upload.FilePath,
                Type = NotificationType.ReportPdf,
                Channel = NotificationChannel.WhatsAppPdf,
                Status = whatsAppStatus,
                ProviderResponse = _settings.WhatsAppEnabled ? null : "WhatsApp provider disabled."
            });

            return new LabReportNotificationSummaryDto
            {
                SmsStatus = smsStatus,
                WhatsAppStatus = whatsAppStatus,
                SmsMessage = smsStatus == NotificationStatus.Pending
                    ? "SMS notification queued."
                    : "SMS notification skipped because provider is disabled.",
                WhatsAppMessage = whatsAppStatus == NotificationStatus.Pending
                    ? "WhatsApp PDF notification queued."
                    : "WhatsApp PDF notification skipped because provider is disabled."
            };
        }

        public async Task<LabReportNotificationSummaryDto> QueueResultReadyNotificationsAsync(
            LabReport report,
            CancellationToken cancellationToken = default)
        {
            var latestSms = await GetLatestSmsLogAsync(report.Id, cancellationToken);
            var latestWhatsApp = await GetLatestWhatsAppLogAsync(report.Id, cancellationToken);

            var smsStatus = latestSms?.Status ?? (_settings.SmsEnabled ? NotificationStatus.Pending : NotificationStatus.Skipped);
            var whatsAppStatus = latestWhatsApp?.Status ?? (_settings.WhatsAppEnabled ? NotificationStatus.Pending : NotificationStatus.Skipped);

            if (latestSms is null)
            {
                var replacements = BuildTemplateReplacements(report, upload: null);
                var smsMessage = await RenderTemplateAsync(
                    NotificationType.ReportReady,
                    NotificationChannel.Sms,
                    "Your lab report for ticket {TicketNumber} is ready. Please contact your BMU/Lab for details.",
                    replacements,
                    cancellationToken);

                _context.SmsNotificationLogs.Add(new SmsNotificationLog
                {
                    PatientId = report.PatientId,
                    SampleTicketId = report.SampleTicketId,
                    LabReportId = report.Id,
                    Recipient = report.Patient.ContactNumber,
                    Message = smsMessage,
                    Type = NotificationType.ReportReady,
                    Channel = NotificationChannel.Sms,
                    Status = smsStatus,
                    ProviderResponse = _settings.SmsEnabled ? null : "SMS provider disabled."
                });
            }

            if (latestWhatsApp is null)
            {
                var replacements = BuildTemplateReplacements(report, upload: null);
                var whatsAppMessage = await RenderTemplateAsync(
                    NotificationType.ReportReady,
                    NotificationChannel.WhatsAppText,
                    "Your lab report for ticket {TicketNumber} is ready. Please contact your BMU/Lab for details.",
                    replacements,
                    cancellationToken);

                _context.WhatsAppNotificationLogs.Add(new WhatsAppNotificationLog
                {
                    PatientId = report.PatientId,
                    SampleTicketId = report.SampleTicketId,
                    LabReportId = report.Id,
                    Recipient = string.IsNullOrWhiteSpace(report.Patient.WhatsAppNumber)
                        ? report.Patient.ContactNumber
                        : report.Patient.WhatsAppNumber,
                    Message = whatsAppMessage,
                    Type = NotificationType.ReportReady,
                    Channel = NotificationChannel.WhatsAppText,
                    Status = whatsAppStatus,
                    ProviderResponse = _settings.WhatsAppEnabled ? null : "WhatsApp provider disabled."
                });
            }

            return new LabReportNotificationSummaryDto
            {
                SmsStatus = smsStatus,
                WhatsAppStatus = whatsAppStatus,
                SmsMessage = latestSms is null ? "SMS notification logged." : "SMS notification was already logged.",
                WhatsAppMessage = latestWhatsApp is null ? "WhatsApp notification logged." : "WhatsApp notification was already logged."
            };
        }

        public async Task<LabReportNotificationSummaryDto> ProcessReportNotificationLogsAsync(
            Guid labReportId,
            CancellationToken cancellationToken = default)
        {
            var hasNewLogs = false;
            var smsLog = await GetLatestSmsLogAsync(labReportId, cancellationToken);
            if (smsLog?.Status == NotificationStatus.Pending)
            {
                var result = await _smsService.SendAsync(
                    new SmsNotificationRequest
                    {
                        NotificationLogId = smsLog.Id,
                        Recipient = smsLog.Recipient,
                        Message = smsLog.Message,
                        ReferenceId = smsLog.LabReportId?.ToString()
                    },
                    cancellationToken);

                _context.SmsNotificationLogs.Add(CreateResultLog(smsLog, result));
                hasNewLogs = true;
            }

            var whatsAppLog = await GetLatestWhatsAppLogAsync(labReportId, cancellationToken);
            if (whatsAppLog?.Status == NotificationStatus.Pending)
            {
                var result = await _whatsAppService.SendAsync(
                    new WhatsAppNotificationRequest
                    {
                        NotificationLogId = whatsAppLog.Id,
                        Recipient = whatsAppLog.Recipient,
                        Message = whatsAppLog.Message,
                        AttachmentPath = whatsAppLog.AttachmentPath,
                        ReportLink = BuildReportLink(whatsAppLog.LabReportId),
                        ReferenceId = whatsAppLog.LabReportId?.ToString()
                    },
                    cancellationToken);

                _context.WhatsAppNotificationLogs.Add(CreateResultLog(whatsAppLog, result));
                hasNewLogs = true;
            }

            if (hasNewLogs)
            {
                await _context.SaveChangesAsync(cancellationToken);
            }

            return await BuildSummaryAsync(labReportId, cancellationToken);
        }

        public async Task<Result<IReadOnlyList<NotificationLogDto>>> GetReportNotificationsAsync(
            Guid currentUserId,
            Guid labReportId,
            CancellationToken cancellationToken = default)
        {
            if (!await CanAccessReportNotificationsAsync(currentUserId, labReportId, cancellationToken))
            {
                return Result<IReadOnlyList<NotificationLogDto>>.Fail(
                    "You are not allowed to view notifications for this report.",
                    statusCode: 403);
            }

            var sms = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .ToListAsync(cancellationToken);

            var whatsApp = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<NotificationLogDto>>.Ok(
                sms.Select(ToDto)
                    .Concat(whatsApp.Select(ToDto))
                    .OrderByDescending(item => item.SentAt)
                    .ThenBy(item => item.Channel)
                    .ToList());
        }

        public async Task<Result<NotificationRetryResultDto>> RetryNotificationAsync(
            Guid currentUserId,
            Guid notificationLogId,
            NotificationChannel channel,
            CancellationToken cancellationToken = default)
        {
            if (channel == NotificationChannel.Sms)
            {
                var smsLog = await _context.SmsNotificationLogs
                    .FirstOrDefaultAsync(item => item.Id == notificationLogId, cancellationToken);

                if (smsLog is null)
                {
                    return Result<NotificationRetryResultDto>.Fail("SMS notification log was not found.", statusCode: 404);
                }

                var retryCheck = await QueueRetryAsync(currentUserId, smsLog, cancellationToken);
                if (!retryCheck.Success)
                {
                    return Result<NotificationRetryResultDto>.Fail(retryCheck.Message, retryCheck.Errors, retryCheck.StatusCode);
                }

                await ProcessReportNotificationLogsAsync(smsLog.LabReportId!.Value, cancellationToken);
                var refreshed = await GetLatestSmsLogAsync(smsLog.LabReportId.Value, cancellationToken);

                return Result<NotificationRetryResultDto>.Ok(new NotificationRetryResultDto
                {
                    Log = ToDto(refreshed!),
                    ResultMessage = refreshed!.Status.ToString()
                });
            }

            if (channel is NotificationChannel.WhatsAppPdf or NotificationChannel.WhatsAppText)
            {
                var whatsAppLog = await _context.WhatsAppNotificationLogs
                    .FirstOrDefaultAsync(item => item.Id == notificationLogId, cancellationToken);

                if (whatsAppLog is null)
                {
                    return Result<NotificationRetryResultDto>.Fail("WhatsApp notification log was not found.", statusCode: 404);
                }

                var retryCheck = await QueueRetryAsync(currentUserId, whatsAppLog, cancellationToken);
                if (!retryCheck.Success)
                {
                    return Result<NotificationRetryResultDto>.Fail(retryCheck.Message, retryCheck.Errors, retryCheck.StatusCode);
                }

                await ProcessReportNotificationLogsAsync(whatsAppLog.LabReportId!.Value, cancellationToken);
                var refreshed = await GetLatestWhatsAppLogAsync(whatsAppLog.LabReportId.Value, cancellationToken);

                return Result<NotificationRetryResultDto>.Ok(new NotificationRetryResultDto
                {
                    Log = ToDto(refreshed!),
                    ResultMessage = refreshed!.Status.ToString()
                });
            }

            return Result<NotificationRetryResultDto>.Fail("Unsupported notification channel.", statusCode: 400);
        }

        private async Task<Result> QueueRetryAsync(
            Guid currentUserId,
            SmsNotificationLog log,
            CancellationToken cancellationToken)
        {
            if (!log.LabReportId.HasValue ||
                !await CanAccessReportNotificationsAsync(currentUserId, log.LabReportId.Value, cancellationToken))
            {
                return Result.Fail("You are not allowed to retry this notification.", statusCode: 403);
            }

            if (log.Status == NotificationStatus.Sent)
            {
                return Result.Fail("Sent notifications are not resent automatically.", statusCode: 409);
            }

            var latest = await GetLatestSmsLogAsync(log.LabReportId.Value, cancellationToken);
            if (latest?.Status == NotificationStatus.Sent)
            {
                return Result.Fail("Sent notifications are not resent automatically.", statusCode: 409);
            }

            _context.SmsNotificationLogs.Add(new SmsNotificationLog
            {
                PatientId = log.PatientId,
                SampleTicketId = log.SampleTicketId,
                LabReportId = log.LabReportId,
                Recipient = log.Recipient,
                Message = log.Message,
                Type = log.Type,
                Channel = log.Channel,
                Status = NotificationStatus.Pending,
                RetryCount = (latest?.RetryCount ?? log.RetryCount) + 1,
                ProviderResponse = "Retry requested."
            });

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }

        private async Task<Result> QueueRetryAsync(
            Guid currentUserId,
            WhatsAppNotificationLog log,
            CancellationToken cancellationToken)
        {
            if (!log.LabReportId.HasValue ||
                !await CanAccessReportNotificationsAsync(currentUserId, log.LabReportId.Value, cancellationToken))
            {
                return Result.Fail("You are not allowed to retry this notification.", statusCode: 403);
            }

            if (log.Status == NotificationStatus.Sent)
            {
                return Result.Fail("Sent notifications are not resent automatically.", statusCode: 409);
            }

            var latest = await GetLatestWhatsAppLogAsync(log.LabReportId.Value, cancellationToken);
            if (latest?.Status == NotificationStatus.Sent)
            {
                return Result.Fail("Sent notifications are not resent automatically.", statusCode: 409);
            }

            _context.WhatsAppNotificationLogs.Add(new WhatsAppNotificationLog
            {
                PatientId = log.PatientId,
                SampleTicketId = log.SampleTicketId,
                LabReportId = log.LabReportId,
                Recipient = log.Recipient,
                Message = log.Message,
                AttachmentPath = log.AttachmentPath,
                Type = log.Type,
                Channel = log.Channel,
                Status = NotificationStatus.Pending,
                RetryCount = (latest?.RetryCount ?? log.RetryCount) + 1,
                ProviderResponse = "Retry requested."
            });

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }

        private Task<SmsNotificationLog?> GetLatestSmsLogAsync(
            Guid labReportId,
            CancellationToken cancellationToken)
        {
            return _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private Task<WhatsAppNotificationLog?> GetLatestWhatsAppLogAsync(
            Guid labReportId,
            CancellationToken cancellationToken)
        {
            return _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<bool> CanAccessReportNotificationsAsync(
            Guid currentUserId,
            Guid labReportId,
            CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return false;
            }

            if (profile.UserType == UserType.Admin)
            {
                return true;
            }

            if (profile.UserType != UserType.LabStaff || !profile.LaboratoryId.HasValue)
            {
                return false;
            }

            return await _context.LabReports
                .AsNoTracking()
                .AnyAsync(
                    item => item.Id == labReportId && item.LaboratoryId == profile.LaboratoryId.Value,
                    cancellationToken);
        }

        private async Task<LabReportNotificationSummaryDto> BuildSummaryAsync(
            Guid labReportId,
            CancellationToken cancellationToken)
        {
            var sms = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var whatsApp = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == labReportId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            return new LabReportNotificationSummaryDto
            {
                SmsStatus = sms?.Status ?? NotificationStatus.Skipped,
                WhatsAppStatus = whatsApp?.Status ?? NotificationStatus.Skipped,
                SmsMessage = sms?.ErrorMessage ?? sms?.ProviderResponse ?? sms?.Status.ToString() ?? "SMS notification unavailable.",
                WhatsAppMessage = whatsApp?.ErrorMessage ?? whatsApp?.ProviderResponse ?? whatsApp?.Status.ToString() ?? "WhatsApp notification unavailable."
            };
        }

        private async Task<string> RenderTemplateAsync(
            NotificationType type,
            NotificationChannel channel,
            string defaultTemplate,
            IReadOnlyDictionary<string, string> replacements,
            CancellationToken cancellationToken)
        {
            var template = await _context.NotificationTemplates
                .AsNoTracking()
                .Where(item => item.IsActive && !item.IsDeleted && item.Type == type && item.Channel == channel)
                .OrderBy(item => item.Code)
                .Select(item => item.BodyTemplate)
                .FirstOrDefaultAsync(cancellationToken);

            var message = string.IsNullOrWhiteSpace(template) ? defaultTemplate : template;
            foreach (var replacement in replacements)
            {
                message = message.Replace($"{{{replacement.Key}}}", replacement.Value, StringComparison.OrdinalIgnoreCase);
            }

            return message;
        }

        private IReadOnlyDictionary<string, string> BuildTemplateReplacements(
            LabReport report,
            LabReportUpload? upload)
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["PatientName"] = report.Patient.FullName,
                ["TicketNumber"] = report.SampleTicket.TicketNumber,
                ["BarcodeValue"] = report.SampleBarcode?.BarcodeValue ?? string.Empty,
                ["CNNumber"] = report.SampleBarcode?.CNNumber ?? string.Empty,
                ["ReportNumber"] = report.ReportNumber,
                ["ReportLink"] = BuildReportLink(report.Id) ?? string.Empty,
                ["LabName"] = report.Laboratory.Name,
                ["SupportContact"] = string.Empty,
                ["FileName"] = upload?.OriginalFileName ?? string.Empty
            };
        }

        private string? BuildReportLink(Guid? labReportId)
        {
            if (!labReportId.HasValue || string.IsNullOrWhiteSpace(_settings.ReportDownloadBaseUrl))
            {
                return null;
            }

            return $"{_settings.ReportDownloadBaseUrl.TrimEnd('/')}/{labReportId.Value}/download";
        }

        private static SmsNotificationLog CreateResultLog(SmsNotificationLog source, NotificationProviderResult result)
        {
            return new SmsNotificationLog
            {
                PatientId = source.PatientId,
                SampleTicketId = source.SampleTicketId,
                LabReportId = source.LabReportId,
                Recipient = source.Recipient,
                Message = source.Message,
                Type = source.Type,
                Channel = source.Channel,
                Status = ToStatus(result),
                ProviderResponse = BuildProviderResponse(result),
                ErrorMessage = result.Success || result.Skipped ? null : result.SafeMessage,
                RetryCount = source.RetryCount,
                SentAt = result.Success ? result.SentAt : null
            };
        }

        private static WhatsAppNotificationLog CreateResultLog(WhatsAppNotificationLog source, NotificationProviderResult result)
        {
            return new WhatsAppNotificationLog
            {
                PatientId = source.PatientId,
                SampleTicketId = source.SampleTicketId,
                LabReportId = source.LabReportId,
                Recipient = source.Recipient,
                Message = source.Message,
                AttachmentPath = source.AttachmentPath,
                Type = source.Type,
                Channel = source.Channel,
                Status = ToStatus(result),
                ProviderResponse = BuildProviderResponse(result),
                ErrorMessage = result.Success || result.Skipped ? null : result.SafeMessage,
                RetryCount = source.RetryCount,
                SentAt = result.Success ? result.SentAt : null
            };
        }

        private static NotificationStatus ToStatus(NotificationProviderResult result)
        {
            if (result.Success)
            {
                return NotificationStatus.Sent;
            }

            return result.Skipped ? NotificationStatus.Skipped : NotificationStatus.Failed;
        }

        private static string BuildProviderResponse(NotificationProviderResult result)
        {
            var parts = new[]
            {
                result.SafeMessage,
                string.IsNullOrWhiteSpace(result.ProviderStatus) ? null : $"Status: {result.ProviderStatus}",
                string.IsNullOrWhiteSpace(result.ProviderMessageId) ? null : $"ProviderMessageId: {result.ProviderMessageId}",
                string.IsNullOrWhiteSpace(result.ErrorCode) ? null : $"ErrorCode: {result.ErrorCode}"
            };

            return string.Join(" | ", parts.Where(item => !string.IsNullOrWhiteSpace(item)));
        }

        private static NotificationLogDto ToDto(SmsNotificationLog log)
        {
            return new NotificationLogDto
            {
                Id = log.Id,
                LabReportId = log.LabReportId,
                Channel = log.Channel.ToString(),
                Type = log.Type.ToString(),
                Status = log.Status.ToString(),
                RecipientMasked = MaskRecipient(log.Recipient),
                Message = log.Message,
                RetryCount = log.RetryCount,
                SentAt = log.SentAt,
                ProviderResponse = log.ProviderResponse ?? string.Empty,
                ErrorMessage = log.ErrorMessage ?? string.Empty
            };
        }

        private static NotificationLogDto ToDto(WhatsAppNotificationLog log)
        {
            return new NotificationLogDto
            {
                Id = log.Id,
                LabReportId = log.LabReportId,
                Channel = log.Channel.ToString(),
                Type = log.Type.ToString(),
                Status = log.Status.ToString(),
                RecipientMasked = MaskRecipient(log.Recipient),
                Message = log.Message,
                RetryCount = log.RetryCount,
                SentAt = log.SentAt,
                ProviderResponse = log.ProviderResponse ?? string.Empty,
                ErrorMessage = log.ErrorMessage ?? string.Empty
            };
        }

        private static string MaskRecipient(string recipient)
        {
            if (string.IsNullOrWhiteSpace(recipient))
            {
                return string.Empty;
            }

            var trimmed = recipient.Trim();
            return trimmed.Length <= 4
                ? "****"
                : $"{new string('*', Math.Max(0, trimmed.Length - 4))}{trimmed[^4..]}";
        }
    }
}
