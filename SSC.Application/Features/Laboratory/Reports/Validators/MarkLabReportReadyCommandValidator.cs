using FluentValidation;
using SSC.Application.Features.Laboratory.Reports.Commands;

namespace SSC.Application.Features.Laboratory.Reports.Validators
{
    public sealed class MarkLabReportReadyCommandValidator : AbstractValidator<MarkLabReportReadyCommand>
    {
        public MarkLabReportReadyCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.SampleTicketId).NotEmpty();
            RuleFor(command => command.Request.Remarks).MaximumLength(500);
        }
    }
}
