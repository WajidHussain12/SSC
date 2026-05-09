using FluentValidation;
using SSC.Application.Features.ProjectManager.PickupQueue.Commands;

namespace SSC.Application.Features.ProjectManager.PickupQueue.Validators
{
    public sealed class AssignPickupRequestsCommandValidator : AbstractValidator<AssignPickupRequestsCommand>
    {
        public AssignPickupRequestsCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.Request.RiderId).NotEmpty();
            RuleFor(command => command.Request)
                .Must(request => request.PickupRequestIds.Count > 0 || request.BmuIds.Count > 0)
                .WithMessage("At least one pickup request or BMU is required.");
        }
    }

    public sealed class ModifyPickupAssignmentCommandValidator : AbstractValidator<ModifyPickupAssignmentCommand>
    {
        public ModifyPickupAssignmentCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.Reason).NotEmpty().MaximumLength(1000);
        }
    }

    public sealed class CancelProjectManagerPickupRequestCommandValidator : AbstractValidator<CancelProjectManagerPickupRequestCommand>
    {
        public CancelProjectManagerPickupRequestCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.PickupRequestId).NotEmpty();
            RuleFor(command => command.Request.Reason).NotEmpty().MaximumLength(1000);
        }
    }

    public sealed class CancelProjectManagerAssignmentCommandValidator : AbstractValidator<CancelProjectManagerAssignmentCommand>
    {
        public CancelProjectManagerAssignmentCommandValidator()
        {
            RuleFor(command => command.CurrentUserId).NotEmpty();
            RuleFor(command => command.AssignmentId).NotEmpty();
            RuleFor(command => command.Request.Reason).NotEmpty().MaximumLength(1000);
        }
    }
}
