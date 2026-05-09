using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Laboratory.Reports.Commands;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Features.Laboratory.Reports.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;
using SSC.Domain.Enums;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
    [ApiController]
    [Route("api/laboratory/reports")]
    public sealed class LaboratoryReportsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LaboratoryReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("worklist")]
        public async Task<IActionResult> Worklist(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetLabReportWorklistQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetLabReportDetailsQuery(userId, id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("mark-ready")]
        public async Task<IActionResult> MarkReady(
            [FromBody] MarkLabReportReadyRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new MarkLabReportReadyCommand(userId, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id:guid}/upload")]
        [RequestSizeLimit(25_000_000)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(
            Guid id,
            [FromForm] UploadLabReportFormRequest form,
            CancellationToken cancellationToken = default)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            if (form.File is null || form.File.Length <= 0)
            {
                var missingFile = Result<object>.Fail("File is required.", statusCode: StatusCodes.Status400BadRequest);
                return StatusCode(missingFile.StatusCode, missingFile);
            }

            await using var stream = form.File.OpenReadStream();
            var request = new UploadLabReportFileRequest
            {
                LabReportId = id,
                Content = stream,
                FileName = form.File.FileName,
                ContentType = form.File.ContentType,
                FileSize = form.File.Length,
                UploadSource = form.UploadSource,
                Remarks = form.Remarks
            };

            var result = await _mediator.Send(new UploadLabReportCommand(userId, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id:guid}/finalize")]
        public async Task<IActionResult> Finalize(
            Guid id,
            [FromBody] FinalizeLabReportRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var commandRequest = new FinalizeLabReportRequest
            {
                LabReportId = id,
                LabReportUploadId = request.LabReportUploadId,
                Confirmed = request.Confirmed
            };

            var result = await _mediator.Send(new FinalizeLabReportCommand(userId, commandRequest), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/notify-result")]
        public async Task<IActionResult> NotifyResult(
            Guid id,
            [FromBody] NotifyLabReportResultRequest? request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var commandRequest = request is null
                ? new NotifyLabReportResultRequest { LabReportId = id }
                : new NotifyLabReportResultRequest
                {
                    LabReportId = id,
                    SendSms = request.SendSms,
                    SendWhatsApp = request.SendWhatsApp,
                    Platform = request.Platform,
                    CapturedAt = request.CapturedAt,
                    ClientActionId = request.ClientActionId,
                    Remarks = request.Remarks
                };

            var result = await _mediator.Send(new NotifyLabReportResultCommand(userId, commandRequest), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/complete-task")]
        public async Task<IActionResult> CompleteTask(
            Guid id,
            [FromBody] CompleteLabReportTaskRequest? request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var commandRequest = request is null
                ? new CompleteLabReportTaskRequest { LabReportId = id }
                : new CompleteLabReportTaskRequest
                {
                    LabReportId = id,
                    Platform = request.Platform,
                    CapturedAt = request.CapturedAt,
                    ClientActionId = request.ClientActionId,
                    Remarks = request.Remarks
                };

            var result = await _mediator.Send(new CompleteLabReportTaskCommand(userId, commandRequest), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:guid}/download")]
        public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new DownloadLabReportQuery(userId, id), cancellationToken);
            if (!result.Success || result.Data is null)
            {
                return StatusCode(result.StatusCode, result);
            }

            return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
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

    /// <summary>
    /// Form model for lab report file upload. Bundles IFormFile with metadata
    /// to satisfy Swashbuckle's multipart/form-data generation requirements.
    /// </summary>
    public sealed class UploadLabReportFormRequest
    {
        public IFormFile? File { get; init; }
        public UploadSource UploadSource { get; init; } = UploadSource.DeviceFile;
        public string? Remarks { get; init; }
    }
}
