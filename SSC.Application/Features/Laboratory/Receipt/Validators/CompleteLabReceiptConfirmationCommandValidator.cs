using FluentValidation;
using SSC.Application.Features.Laboratory.Receipt.Commands;

namespace SSC.Application.Features.Laboratory.Receipt.Validators
{
    public sealed class CompleteLabReceiptConfirmationCommandValidator : AbstractValidator<CompleteLabReceiptConfirmationCommand>
    {
        public CompleteLabReceiptConfirmationCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
        }
    }
}
