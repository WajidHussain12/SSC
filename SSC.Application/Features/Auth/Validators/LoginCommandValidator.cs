using FluentValidation;
using SSC.Application.Features.Auth.Commands;

namespace SSC.Application.Features.Auth.Validators
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(command => command.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(command => command.Password)
                .NotEmpty();
        }
    }
}
