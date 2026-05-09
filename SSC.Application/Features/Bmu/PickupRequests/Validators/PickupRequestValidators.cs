using FluentValidation;
using SSC.Application.Features.Bmu.PickupRequests.Commands;

namespace SSC.Application.Features.Bmu.PickupRequests.Validators
{
    public sealed class CreatePickupRequestCommandValidator : AbstractValidator<CreatePickupRequestCommand>
    {
        public CreatePickupRequestCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.Remarks).MaximumLength(1000);
            RuleFor(command => command.Request.ClientActionId).MaximumLength(64);
            RuleFor(command => command.Request.IdempotencyKey).MaximumLength(64);
        }
    }

    public sealed class CancelPickupRequestCommandValidator : AbstractValidator<CancelPickupRequestCommand>
    {
        public CancelPickupRequestCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.PickupRequestId).NotEmpty();
            RuleFor(command => command.Request.Reason).NotEmpty().MaximumLength(1000);
        }
    }
}
