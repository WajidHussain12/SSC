using FluentValidation;
using SSC.Application.Features.BmuAdmin.Users.Commands;

namespace SSC.Application.Features.BmuAdmin.Users.Validators
{
    public sealed class UpdateOwnBmuStaffCommandValidator : AbstractValidator<UpdateOwnBmuStaffCommand>
    {
        public UpdateOwnBmuStaffCommandValidator()
        {
            RuleFor(command => command.BmuAdminUserId).NotEmpty();
            RuleFor(command => command.Request.UserId).NotEmpty();
            RuleFor(command => command.Request.FullName).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.ContactNumber).MaximumLength(30);
            RuleFor(command => command.Request.WhatsAppNumber).MaximumLength(30);
        }
    }
}
