using FluentValidation;
using SSC.Application.Features.ProjectManager.Assignments.Commands;

namespace SSC.Application.Features.ProjectManager.Assignments.Validators
{
    public sealed class CreateBmuRiderAssignmentCommandValidator : AbstractValidator<CreateBmuRiderAssignmentCommand>
    {
        public CreateBmuRiderAssignmentCommandValidator()
        {
            RuleFor(command => command.ProjectManagerUserId).NotEmpty();
            RuleFor(command => command.Request.RiderId).NotEmpty();
            RuleFor(command => command.Request.BmuId).NotEmpty();
            RuleFor(command => command.Request.LaboratoryId).NotEmpty();
        }
    }
}
