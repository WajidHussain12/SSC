namespace SSC.Application.Features.Navigation.DTOs
{
    public sealed class NavigationMenuItemDto
    {
        public string Code { get; init; } = string.Empty;

        public string Title { get; init; } = string.Empty;

        public string? Route { get; init; }

        public string? IconCssClass { get; init; }

        public int SortOrder { get; init; }

        public IReadOnlyList<NavigationMenuItemDto> Children { get; init; } = Array.Empty<NavigationMenuItemDto>();
    }
}
