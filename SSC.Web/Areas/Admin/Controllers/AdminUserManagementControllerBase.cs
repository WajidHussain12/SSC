using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Admin;
using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public abstract class AdminUserManagementControllerBase : Controller
    {
        private readonly ISscApiClient _apiClient;
        private readonly string _listEndpoint;
        private readonly string _postEndpoint;
        private readonly string _title;
        private readonly string _description;

        protected AdminUserManagementControllerBase(
            ISscApiClient apiClient,
            string listEndpoint,
            string postEndpoint,
            string title,
            string description)
        {
            _apiClient = apiClient;
            _listEndpoint = listEndpoint;
            _postEndpoint = postEndpoint;
            _title = title;
            _description = description;
        }

        protected virtual bool RequiresBmu => false;
        protected virtual bool RequiresLaboratory => false;
        protected virtual bool IsRiderRegistration => false;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(
                "~/Areas/Admin/Views/UserManagement/Index.cshtml",
                await BuildPageAsync(new RegisterUserViewModel(), null, null, cancellationToken));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RegisterUserViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Areas/Admin/Views/UserManagement/Index.cshtml",
                    await BuildPageAsync(model, null, "Please correct the highlighted fields.", cancellationToken));
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, _postEndpoint)
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<UserListItemViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return View(
                    "~/Areas/Admin/Views/UserManagement/Index.cshtml",
                    await BuildPageAsync(new RegisterUserViewModel(), "User registered successfully.", null, cancellationToken));
            }

            return View(
                "~/Areas/Admin/Views/UserManagement/Index.cshtml",
                await BuildPageAsync(model, null, result?.Message ?? "User could not be registered.", cancellationToken));
        }

        private async Task<UserManagementPageViewModel> BuildPageAsync(
            RegisterUserViewModel form,
            string? success,
            string? error,
            CancellationToken cancellationToken)
        {
            var users = await _apiClient.GetAsync<ApiResult<IReadOnlyList<UserListItemViewModel>>>(
                _listEndpoint,
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);

            return new UserManagementPageViewModel
            {
                Title = _title,
                Description = _description,
                PostRoute = _postEndpoint,
                RequiresBmu = RequiresBmu,
                RequiresLaboratory = RequiresLaboratory,
                IsRiderRegistration = IsRiderRegistration,
                Lookups = lookups?.Data ?? new AdminLookupDataViewModel(),
                Users = users?.Data ?? Array.Empty<UserListItemViewModel>(),
                Form = form,
                SuccessMessage = success,
                ErrorMessage = error
            };
        }
    }
}
