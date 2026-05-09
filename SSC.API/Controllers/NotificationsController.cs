using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Notifications.Commands;
using SSC.Application.Features.Notifications.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;
using SSC.Domain.Enums;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
    [ApiController]
    [Route("api/notifications")]
    public sealed class NotificationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NotificationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("reports/{labReportId:guid}")]
        public async Task<IActionResult> ReportNotifications(
            Guid labReportId,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new GetReportNotificationsQuery(userId, labReportId),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{channel}/{notificationLogId:guid}/retry")]
        public async Task<IActionResult> Retry(
            string channel,
            Guid notificationLogId,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            if (!TryParseChannel(channel, out var parsedChannel))
            {
                var invalid = Result<object>.Fail("Unsupported notification channel.", statusCode: StatusCodes.Status400BadRequest);
                return StatusCode(invalid.StatusCode, invalid);
            }

            var result = await _mediator.Send(
                new RetryNotificationCommand(userId, parsedChannel, notificationLogId),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out userId);
        }

        private static bool TryParseChannel(string channel, out NotificationChannel notificationChannel)
        {
            notificationChannel = channel.Trim().ToLowerInvariant() switch
            {
                "sms" => NotificationChannel.Sms,
                "whatsapp" => NotificationChannel.WhatsAppPdf,
                "whatsapp-pdf" => NotificationChannel.WhatsAppPdf,
                "whatsapp-text" => NotificationChannel.WhatsAppText,
                _ => default
            };

            return notificationChannel != default;
        }

        private IActionResult UnauthorizedResult()
        {
            var result = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
            return StatusCode(result.StatusCode, result);
        }
    }
}
