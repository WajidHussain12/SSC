using SSC.Application.Features.Navigation.DTOs;

namespace SSC.Application.Interfaces.Navigation
{
    public interface INavigationMenuService
    {
        Task<IReadOnlyList<NavigationMenuItemDto>> GetMenuAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
