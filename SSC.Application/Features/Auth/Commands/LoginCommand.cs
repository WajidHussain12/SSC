using MediatR;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Commands
{
    public sealed record LoginCommand(string Email, string Password)
        : IRequest<Result<LoginResponseDto>>;
}
