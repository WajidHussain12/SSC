using FluentValidation;
using SSC.Application.Features.Admin.Users.Commands;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Admin.Users.Validators
{
    public sealed class RegisterAdminUserCommandValidator : AbstractValidator<RegisterAdminUserCommand>
    {
        public RegisterAdminUserCommandValidator()
        {
            RuleFor(command => command.Request.FullName).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.Email).NotEmpty().EmailAddress();
            RuleFor(command => command.Request.Password).NotEmpty().MinimumLength(8);
            RuleFor(command => command.Request.ContactNumber).MaximumLength(30);

            When(command => command.UserType is UserType.BmuAdmin or UserType.BmuStaff, () =>
            {
                RuleFor(command => command.Request.BmuId).NotEmpty();
            });

            When(command => command.UserType == UserType.LabStaff, () =>
            {
                RuleFor(command => command.Request.LaboratoryId).NotEmpty();
            });

            When(command => command.UserType == UserType.Rider, () =>
            {
                RuleFor(command => command.Request.RiderType).NotEmpty();
                RuleFor(command => command.Request.ContactNumber).NotEmpty();
            });
        }
    }
}
