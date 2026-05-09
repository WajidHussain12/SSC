using FluentValidation;
using SSC.Application.Features.Rider.Assignments.Commands;

namespace SSC.Application.Features.Rider.Assignments.Validators
{
    public sealed class ScanPickupBarcodeCommandValidator : AbstractValidator<ScanPickupBarcodeCommand>
    {
        public ScanPickupBarcodeCommandValidator()
        {
            RuleFor(command => command.RiderUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.BarcodeValue).NotEmpty().MaximumLength(128);
            RuleFor(command => command.Request.CNNumber).NotEmpty().MaximumLength(128);
        }
    }
}
