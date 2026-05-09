using MediatR;
using SSC.Application.Features.Auth.Commands;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.Interfaces.Identity;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Handlers.CommandHandlers
{
    public sealed class LoginCommandHandler
        : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
    {
        private readonly IAuthService _authService;

        public LoginCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public Task<Result<LoginResponseDto>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            return _authService.LoginAsync(
                new LoginRequestDto
                {
                    Email = request.Email,
                    Password = request.Password
                },
                cancellationToken);
        }
    }
}
