using MediatR;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Auth.Queries
{
    public sealed record GetCurrentUserQuery(Guid UserId)
        : IRequest<Result<CurrentUserDto>>;
}
