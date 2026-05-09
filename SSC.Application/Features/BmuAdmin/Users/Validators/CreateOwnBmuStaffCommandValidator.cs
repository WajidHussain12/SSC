using FluentValidation;
using SSC.Application.Features.BmuAdmin.Users.Commands;

namespace SSC.Application.Features.BmuAdmin.Users.Validators
{
    public sealed class CreateOwnBmuStaffCommandValidator : AbstractValidator<CreateOwnBmuStaffCommand>
    {
        public CreateOwnBmuStaffCommandValidator()
        {
            RuleFor(command => command.BmuAdminUserId).NotEmpty();
            RuleFor(command => command.Request.FullName).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(command => command.Request.Password).NotEmpty().MinimumLength(8);
            RuleFor(command => command.Request.ContactNumber).MaximumLength(30);
            RuleFor(command => command.Request.WhatsAppNumber).MaximumLength(30);
        }
    }
}
