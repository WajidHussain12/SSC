using FluentValidation;
using SSC.Application.Features.Laboratory.Receipt.Commands;

namespace SSC.Application.Features.Laboratory.Receipt.Validators
{
    public sealed class ManualLabReceiptConfirmationCommandValidator : AbstractValidator<ManualLabReceiptConfirmationCommand>
    {
        public ManualLabReceiptConfirmationCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.SampleBarcodeId).NotEmpty();
            RuleFor(command => command.Request.Condition).IsInEnum();
            RuleFor(command => command.Request.Remarks)
                .NotEmpty()
                .MaximumLength(500)
                .WithMessage("Manual confirmation remarks are required.");
        }
    }
}
