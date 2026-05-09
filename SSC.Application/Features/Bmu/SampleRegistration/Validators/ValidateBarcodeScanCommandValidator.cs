using FluentValidation;
using SSC.Application.Features.Bmu.SampleRegistration.Commands;

namespace SSC.Application.Features.Bmu.SampleRegistration.Validators
{
    public sealed class ValidateBarcodeScanCommandValidator : AbstractValidator<ValidateBarcodeScanCommand>
    {
        public ValidateBarcodeScanCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.BarcodeValue).NotEmpty().MaximumLength(128);
            RuleFor(command => command.Request.CNNumber).NotEmpty().MaximumLength(128);
        }
    }
}
