using MediatR;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Masters.Commands
{
    public sealed record SaveAreaCommand(SaveAreaRequest Request) : IRequest<Result<AreaDto>>;
}
