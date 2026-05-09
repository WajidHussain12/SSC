using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Users.Commands
{
    public sealed record ResetUserPasswordCommand(ResetPasswordRequest Request) : IRequest<Result>;
}
