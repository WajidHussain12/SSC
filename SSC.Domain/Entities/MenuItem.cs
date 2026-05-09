using SSC.Domain.Common;

namespace SSC.Domain.Entities
{
    public class MenuItem : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? IconCssClass { get; set; }

        public string? Route { get; set; }

        public int SortOrder { get; set; }

        public bool IsVisible { get; set; } = true;

        public Guid? ScreenId { get; set; }

        public Screen? Screen { get; set; }

        public Guid? ParentMenuItemId { get; set; }

        public MenuItem? ParentMenuItem { get; set; }

        public ICollection<MenuItem> Children { get; set; } = new List<MenuItem>();
    }
}
