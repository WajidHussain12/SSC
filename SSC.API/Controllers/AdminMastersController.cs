using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Admin.Masters.Commands;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.Features.Admin.Masters.Queries;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = SystemRoles.Admin)]
    [ApiController]
    [Route("api/admin")]
    public sealed class AdminMastersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminMastersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("lookups")]
        public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAdminLookupsQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("cities")]
        public async Task<IActionResult> Cities(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCitiesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("cities")]
        public async Task<IActionResult> CreateCity(
            [FromBody] SaveCityRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveCityCommand(request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("cities/{id:guid}")]
        public async Task<IActionResult> UpdateCity(
            Guid id,
            [FromBody] SaveCityRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SaveCityCommand(request with { Id = id }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("areas")]
        public async Task<IActionResult> Areas(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAreasQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("areas")]
        public async Task<IActionResult> CreateArea(
            [FromBody] SaveAreaRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveAreaCommand(request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("areas/{id:guid}")]
        public async Task<IActionResult> UpdateArea(
            Guid id,
            [FromBody] SaveAreaRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SaveAreaCommand(request with { Id = id }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("bmus")]
        public async Task<IActionResult> Bmus(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBmusQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bmus")]
        public async Task<IActionResult> CreateBmu(
            [FromBody] SaveBmuRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveBmuCommand(request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("bmus/{id:guid}")]
        public async Task<IActionResult> UpdateBmu(
            Guid id,
            [FromBody] SaveBmuRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SaveBmuCommand(request with { Id = id }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("laboratories")]
        public async Task<IActionResult> Laboratories(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLaboratoriesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("laboratories")]
        public async Task<IActionResult> CreateLaboratory(
            [FromBody] SaveLaboratoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveLaboratoryCommand(request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("laboratories/{id:guid}")]
        public async Task<IActionResult> UpdateLaboratory(
            Guid id,
            [FromBody] SaveLaboratoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SaveLaboratoryCommand(request with { Id = id }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
