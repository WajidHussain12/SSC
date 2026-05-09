using MediatR;
using SSC.Application.Features.Auth.Commands;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Handlers.CommandHandlers
{
    public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
    {
        public Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Ok("Logged out successfully."));
        }
    }
}
