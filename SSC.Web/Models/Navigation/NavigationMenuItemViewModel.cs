namespace SSC.Web.Models.Navigation
{
    public sealed class NavigationMenuItemViewModel
    {
        public string Code { get; init; } = string.Empty;

        public string Title { get; init; } = string.Empty;

        public string? Route { get; init; }

        public string? IconCssClass { get; init; }

        public int SortOrder { get; init; }

        public IReadOnlyList<NavigationMenuItemViewModel> Children { get; init; } =
            Array.Empty<NavigationMenuItemViewModel>();
    }
}
