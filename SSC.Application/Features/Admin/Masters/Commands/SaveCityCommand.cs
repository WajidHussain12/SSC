using MediatR;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Masters.Commands
{
    public sealed record SaveCityCommand(SaveCityRequest Request) : IRequest<Result<CityDto>>;
}
