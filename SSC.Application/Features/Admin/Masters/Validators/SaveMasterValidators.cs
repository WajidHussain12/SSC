using FluentValidation;
using SSC.Application.Features.Admin.Masters.Commands;

namespace SSC.Application.Features.Admin.Masters.Validators
{
    public sealed class SaveCityCommandValidator : AbstractValidator<SaveCityCommand>
    {
        public SaveCityCommandValidator()
        {
            RuleFor(command => command.Request.Name).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.Code).MaximumLength(100);
        }
    }

    public sealed class SaveAreaCommandValidator : AbstractValidator<SaveAreaCommand>
    {
        public SaveAreaCommandValidator()
        {
            RuleFor(command => command.Request.Name).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.CityId).NotEmpty();
            RuleFor(command => command.Request.Code).MaximumLength(100);
        }
    }

    public sealed class SaveBmuCommandValidator : AbstractValidator<SaveBmuCommand>
    {
        public SaveBmuCommandValidator()
        {
            RuleFor(command => command.Request.Code).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Request.Name).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.Address).NotEmpty().MaximumLength(500);
            RuleFor(command => command.Request.CityId).NotEmpty();
        }
    }

    public sealed class SaveLaboratoryCommandValidator : AbstractValidator<SaveLaboratoryCommand>
    {
        public SaveLaboratoryCommandValidator()
        {
            RuleFor(command => command.Request.Code).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Request.Name).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Request.Address).NotEmpty().MaximumLength(500);
            RuleFor(command => command.Request.CityId).NotEmpty();
        }
    }
}
