using MediatR;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Commands
{
    public sealed record LogoutCommand : IRequest<Result>;
}
