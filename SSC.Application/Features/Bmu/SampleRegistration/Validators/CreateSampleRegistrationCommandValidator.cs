using FluentValidation;
using SSC.Application.Features.Bmu.SampleRegistration.Commands;

namespace SSC.Application.Features.Bmu.SampleRegistration.Validators
{
    public sealed class CreateSampleRegistrationCommandValidator : AbstractValidator<CreateSampleRegistrationCommand>
    {
        public CreateSampleRegistrationCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.PatientName).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.PatientMobileNumber)
                .NotEmpty()
                .MaximumLength(30)
                .Matches(@"^[0-9+\-\s]{10,30}$")
                .WithMessage("Patient mobile number is required and must be a valid phone number.");
            RuleFor(command => command.Request.TestTypeCode)
                .NotEmpty()
                .Must(code => new[] { "HIV", "HEP", "TB" }.Contains(code.Trim().ToUpperInvariant()))
                .WithMessage("Test Type must be HIV, HEP, or TB.");
            RuleFor(command => command.Request.Barcodes).NotEmpty();
            RuleForEach(command => command.Request.Barcodes).ChildRules(barcode =>
            {
                barcode.RuleFor(item => item.BarcodeValue).NotEmpty().MaximumLength(128);
                barcode.RuleFor(item => item.CNNumber).NotEmpty().MaximumLength(128);
            });
            RuleFor(command => command.Request.Barcodes)
                .Must(items => items.Select(item => item.BarcodeValue.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == items.Count)
                .WithMessage("Duplicate barcode values are not allowed.");
            RuleFor(command => command.Request.Barcodes)
                .Must(items => items.Select(item => item.CNNumber.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == items.Count)
                .WithMessage("Duplicate CN numbers are not allowed.");
        }
    }
}
