using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Admin;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuAdmin.Controllers
{
    [Area("BmuAdmin")]
    [Authorize(Roles = "BMU Admin,Admin")]
    public sealed class UsersController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public UsersController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await BuildPageAsync(new RegisterUserViewModel(), null, null, cancellationToken));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RegisterUserViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(await BuildPageAsync(model, null, "Please correct the highlighted fields.", cancellationToken));
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/bmu-admin/users")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<UserListItemViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return View(await BuildPageAsync(new RegisterUserViewModel(), "BMU staff user registered successfully.", null, cancellationToken));
            }

            return View(await BuildPageAsync(model, null, result?.Message ?? "BMU staff user could not be registered.", cancellationToken));
        }

        private async Task<UserManagementPageViewModel> BuildPageAsync(
            RegisterUserViewModel form,
            string? success,
            string? error,
            CancellationToken cancellationToken)
        {
            var users = await _apiClient.GetAsync<ApiResult<IReadOnlyList<UserListItemViewModel>>>(
                "api/bmu-admin/users",
                cancellationToken);

            var isAdmin = User.IsInRole("Admin");

            // When a System Admin accesses this screen, load BMU lookups so
            // they can select which BMU the new staff user belongs to.
            var lookups = new AdminLookupDataViewModel();
            if (isAdmin)
            {
                var lookupsResult = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                    "api/admin/lookups",
                    cancellationToken);
                lookups = lookupsResult?.Data ?? lookups;
            }

            return new UserManagementPageViewModel
            {
                Title = "Own BMU Users",
                Description = "Create and view BMU staff users under your assigned BMU.",
                IsBmuAdminScoped = true,
                RequiresBmu = isAdmin,
                Lookups = lookups,
                Users = users?.Data ?? Array.Empty<UserListItemViewModel>(),
                Form = form,
                SuccessMessage = success,
                ErrorMessage = error
            };
        }
    }
}
