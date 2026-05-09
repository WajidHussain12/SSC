using FluentValidation;
using SSC.Application.Features.Laboratory.Receipt.Commands;

namespace SSC.Application.Features.Laboratory.Receipt.Validators
{
    public sealed class ScanLabSampleReceiptCommandValidator : AbstractValidator<ScanLabSampleReceiptCommand>
    {
        public ScanLabSampleReceiptCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.ScanSource).IsInEnum();
            RuleFor(command => command.Request)
                .Must(request => !string.IsNullOrWhiteSpace(request.BarcodeValue) ||
                                 !string.IsNullOrWhiteSpace(request.CNNumber))
                .WithMessage("Barcode value or CN number is required.");
            RuleFor(command => command.Request.BarcodeValue).MaximumLength(128);
            RuleFor(command => command.Request.CNNumber).MaximumLength(128);
            RuleFor(command => command.Request.Remarks).MaximumLength(500);
        }
    }
}
