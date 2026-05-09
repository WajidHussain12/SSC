using FluentValidation;
using SSC.Application.Features.Geofencing.DTOs;

namespace SSC.Application.Features.Geofencing.Validators
{
    public sealed class SaveGeoFenceLocationRequestValidator : AbstractValidator<SaveGeoFenceLocationRequest>
    {
        public SaveGeoFenceLocationRequestValidator()
        {
            RuleFor(request => request.EntityId).NotEmpty();
            RuleFor(request => request.Name).NotEmpty().MaximumLength(150);
            RuleFor(request => request.Latitude).InclusiveBetween(-90, 90);
            RuleFor(request => request.Longitude).InclusiveBetween(-180, 180);
            RuleFor(request => request.RadiusMeters).GreaterThan(0).LessThanOrEqualTo(50000);
        }
    }
}
