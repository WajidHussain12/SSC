using FluentValidation;
using SSC.Application.Features.Laboratory.Reports.Commands;

namespace SSC.Application.Features.Laboratory.Reports.Validators
{
    public sealed class FinalizeLabReportCommandValidator : AbstractValidator<FinalizeLabReportCommand>
    {
        public FinalizeLabReportCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.LabReportId).NotEmpty();
            RuleFor(command => command.Request.LabReportUploadId).NotEmpty();
            RuleFor(command => command.Request.Confirmed)
                .Equal(true)
                .WithMessage("Confirmation is required before finalizing the report.");
        }
    }
}
