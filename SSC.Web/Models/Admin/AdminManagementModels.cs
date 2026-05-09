using System.ComponentModel.DataAnnotations;

namespace SSC.Web.Models.Admin
{
    public sealed class LookupItemViewModel
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }

    public sealed class AdminLookupDataViewModel
    {
        public IReadOnlyList<LookupItemViewModel> Cities { get; init; } = Array.Empty<LookupItemViewModel>();
        public IReadOnlyList<LookupItemViewModel> Areas { get; init; } = Array.Empty<LookupItemViewModel>();
        public IReadOnlyList<LookupItemViewModel> Bmus { get; init; } = Array.Empty<LookupItemViewModel>();
        public IReadOnlyList<LookupItemViewModel> Laboratories { get; init; } = Array.Empty<LookupItemViewModel>();
    }

    public sealed class BmuListItemViewModel
    {
        public Guid Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string CityName { get; init; } = string.Empty;
        public string? AreaName { get; init; }
        public string? ConnectedLaboratoryName { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class LaboratoryListItemViewModel
    {
        public Guid Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string CityName { get; init; } = string.Empty;
        public string? AreaName { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class SaveBmuViewModel
    {
        [Required, MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? ContactPersonName { get; set; }

        [MaxLength(30)]
        public string? ContactNumber { get; set; }

        [Required]
        public Guid CityId { get; set; }

        public Guid? AreaId { get; set; }
        public Guid? ConnectedLaboratoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class SaveLaboratoryViewModel
    {
        [Required, MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? ContactPersonName { get; set; }

        [MaxLength(30)]
        public string? ContactNumber { get; set; }

        [Required]
        public Guid CityId { get; set; }

        public Guid? AreaId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class MasterManagementPageViewModel<TItem, TForm>
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string FormAction { get; init; } = string.Empty;
        public AdminLookupDataViewModel Lookups { get; init; } = new();
        public IReadOnlyList<TItem> Items { get; init; } = Array.Empty<TItem>();
        public TForm Form { get; init; } = default!;
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public sealed class RegisterUserViewModel
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? ContactNumber { get; set; }

        [MaxLength(30)]
        public string? WhatsAppNumber { get; set; }

        public Guid? BmuId { get; set; }
        public Guid? LaboratoryId { get; set; }
        public Guid? CityId { get; set; }
        public Guid? AreaId { get; set; }
        public int? RiderType { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class UserListItemViewModel
    {
        public Guid UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? ContactNumber { get; init; }
        public string Role { get; init; } = string.Empty;
        public string? BmuName { get; init; }
        public string? LaboratoryName { get; init; }
        public string? RiderName { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class UserManagementPageViewModel
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string PostRoute { get; init; } = string.Empty;
        public bool RequiresBmu { get; init; }
        public bool RequiresLaboratory { get; init; }
        public bool IsRiderRegistration { get; init; }
        public bool IsBmuAdminScoped { get; init; }
        public AdminLookupDataViewModel Lookups { get; init; } = new();
        public IReadOnlyList<UserListItemViewModel> Users { get; init; } = Array.Empty<UserListItemViewModel>();
        public RegisterUserViewModel Form { get; init; } = new();
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
