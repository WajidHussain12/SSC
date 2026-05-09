using MediatR;
using SSC.Application.Features.Navigation.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Navigation.Queries
{
    public sealed record GetCurrentUserMenuQuery(Guid UserId)
        : IRequest<Result<IReadOnlyList<NavigationMenuItemDto>>>;
}
