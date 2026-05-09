using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Navigation.Queries;
using SSC.Application.ResultPattern;

namespace SSC.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class NavigationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NavigationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("menu")]
        public async Task<IActionResult> Menu(CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
            {
                var unauthorized = Result<object>.Fail(
                    "Unauthorized.",
                    statusCode: StatusCodes.Status401Unauthorized);
                return StatusCode(unauthorized.StatusCode, unauthorized);
            }

            var result = await _mediator.Send(new GetCurrentUserMenuQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
