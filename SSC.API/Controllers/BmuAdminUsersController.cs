using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Features.BmuAdmin.Users.Commands;
using SSC.Application.Features.BmuAdmin.Users.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.BmuAdmin}")]
    [ApiController]
    [Route("api/bmu-admin/users")]
    public sealed class BmuAdminUsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BmuAdminUsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Users(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetOwnBmuUsersQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new CreateOwnBmuStaffCommand(userId, request),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{userId:guid}")]
        public async Task<IActionResult> Update(
            Guid userId,
            [FromBody] UpdateUserRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var currentUserId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new UpdateOwnBmuStaffCommand(currentUserId, request with { UserId = userId }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{userId:guid}/active")]
        public async Task<IActionResult> SetActive(
            Guid userId,
            [FromBody] SetUserActiveRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var currentUserId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new SetOwnBmuStaffActiveCommand(currentUserId, request with { UserId = userId }),
                cancellationToken);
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
