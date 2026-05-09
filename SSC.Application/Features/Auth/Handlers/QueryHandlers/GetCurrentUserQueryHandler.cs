using MediatR;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.Features.Auth.Queries;
using SSC.Application.Interfaces.Identity;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Handlers.QueryHandlers
{
    public sealed class GetCurrentUserQueryHandler
        : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
    {
        private readonly IAuthService _authService;

        public GetCurrentUserQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public Task<Result<CurrentUserDto>> Handle(
            GetCurrentUserQuery request,
            CancellationToken cancellationToken)
        {
            return _authService.GetCurrentUserAsync(request.UserId, cancellationToken);
        }
    }
}
