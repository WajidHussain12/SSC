using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Offline.Commands;
using SSC.Application.Features.Offline.DTOs;
using SSC.Application.Features.Offline.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/offline")]
    public sealed class OfflineController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OfflineController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync(
            [FromBody] OfflineSyncRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new SyncOfflineActionsCommand(userId, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager}")]
        [HttpGet("actions")]
        public async Task<IActionResult> Actions(
            [FromQuery] OfflineActionMonitorFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetOfflineActionsQuery(userId, filter), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out userId);
        }

        private IActionResult UnauthorizedResult()
        {
            var result = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
            return StatusCode(result.StatusCode, result);
        }
    }
}
