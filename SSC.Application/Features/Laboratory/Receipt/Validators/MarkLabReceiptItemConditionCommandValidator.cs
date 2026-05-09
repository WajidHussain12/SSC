using FluentValidation;
using SSC.Application.Features.Laboratory.Receipt.Commands;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Laboratory.Receipt.Validators
{
    public sealed class MarkLabReceiptItemConditionCommandValidator : AbstractValidator<MarkLabReceiptItemConditionCommand>
    {
        public MarkLabReceiptItemConditionCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.SampleBarcodeId).NotEmpty();
            RuleFor(command => command.Request.Condition).IsInEnum();
            RuleFor(command => command.Request.Remarks)
                .NotEmpty()
                .When(command => command.Request.Condition != LabSampleCondition.Received)
                .WithMessage("Remarks are required for missing, damaged, broken, or rejected samples.");
            RuleFor(command => command.Request.Remarks).MaximumLength(500);
        }
    }
}
