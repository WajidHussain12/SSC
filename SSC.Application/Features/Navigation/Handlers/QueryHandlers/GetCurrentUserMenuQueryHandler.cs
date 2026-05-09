using MediatR;
using SSC.Application.Features.Navigation.DTOs;
using SSC.Application.Features.Navigation.Queries;
using SSC.Application.Interfaces.Navigation;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Navigation.Handlers.QueryHandlers
{
    public sealed class GetCurrentUserMenuQueryHandler
        : IRequestHandler<GetCurrentUserMenuQuery, Result<IReadOnlyList<NavigationMenuItemDto>>>
    {
        private readonly INavigationMenuService _navigationMenuService;

        public GetCurrentUserMenuQueryHandler(INavigationMenuService navigationMenuService)
        {
            _navigationMenuService = navigationMenuService;
        }

        public async Task<Result<IReadOnlyList<NavigationMenuItemDto>>> Handle(
            GetCurrentUserMenuQuery request,
            CancellationToken cancellationToken)
        {
            var menu = await _navigationMenuService.GetMenuAsync(request.UserId, cancellationToken);
            return Result<IReadOnlyList<NavigationMenuItemDto>>.Ok(menu);
        }
    }
}
