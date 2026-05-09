using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Admin.Users.Commands
{
    public sealed record RegisterAdminUserCommand(UserType UserType, RegisterUserRequest Request)
        : IRequest<Result<UserListDto>>;
}
