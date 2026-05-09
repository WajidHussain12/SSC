using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Auth.Commands;
using SSC.Application.Features.Auth.Queries;
using SSC.Application.ResultPattern;

namespace SSC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new LogoutCommand(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
            {
                var unauthorized = Result<object>.Fail(
                    "Unauthorized.",
                    statusCode: StatusCodes.Status401Unauthorized);
                return StatusCode(unauthorized.StatusCode, unauthorized);
            }

            var result = await _mediator.Send(new GetCurrentUserQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
