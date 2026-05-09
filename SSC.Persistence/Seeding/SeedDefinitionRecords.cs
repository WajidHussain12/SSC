namespace SSC.Persistence.Seeding
{
    internal sealed record RoleSeedDefinition(
        string Name,
        string Description);

    internal sealed record PermissionSeedDefinition(
        string Code,
        string Name,
        string Module,
        string Description,
        bool IsScreenPermission = false);

    internal sealed record ScreenSeedDefinition(
        string Code,
        string Name,
        string Module,
        string? AreaName,
        string? ControllerName,
        string? ActionName,
        string Route,
        string IconCssClass,
        int SortOrder);

    internal sealed record MenuItemSeedDefinition(
        string Code,
        string Title,
        string Route,
        string IconCssClass,
        int SortOrder,
        bool IsVisible,
        string? ScreenCode = null,
        string? ParentCode = null);
}
