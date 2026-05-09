using FluentValidation;
using SSC.Application.Features.Laboratory.Reports.Commands;

namespace SSC.Application.Features.Laboratory.Reports.Validators
{
    public sealed class UploadLabReportCommandValidator : AbstractValidator<UploadLabReportCommand>
    {
        public UploadLabReportCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.LabReportId).NotEmpty();
            RuleFor(command => command.Request.FileName).NotEmpty().MaximumLength(255);
            RuleFor(command => command.Request.FileSize).GreaterThan(0);
            RuleFor(command => command.Request.Content).Must(stream => stream != Stream.Null).WithMessage("File is required.");
            RuleFor(command => command.Request.Remarks).MaximumLength(500);
        }
    }
}
