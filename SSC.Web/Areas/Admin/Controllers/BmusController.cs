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
    public sealed class BmusController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public BmusController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await BuildPageAsync(new SaveBmuViewModel(), null, null, cancellationToken));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SaveBmuViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(await BuildPageAsync(model, null, "Please correct the highlighted fields.", cancellationToken));
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/admin/bmus")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<BmuListItemViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return View(await BuildPageAsync(new SaveBmuViewModel(), "BMU saved successfully.", null, cancellationToken));
            }

            return View(await BuildPageAsync(model, null, result?.Message ?? "BMU could not be saved.", cancellationToken));
        }

        private async Task<MasterManagementPageViewModel<BmuListItemViewModel, SaveBmuViewModel>> BuildPageAsync(
            SaveBmuViewModel form,
            string? success,
            string? error,
            CancellationToken cancellationToken)
        {
            var items = await _apiClient.GetAsync<ApiResult<IReadOnlyList<BmuListItemViewModel>>>(
                "api/admin/bmus",
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);

            return new MasterManagementPageViewModel<BmuListItemViewModel, SaveBmuViewModel>
            {
                Title = "BMU Management",
                Description = "Register and maintain BMU locations used for patient sample collection.",
                FormAction = "Index",
                Items = items?.Data ?? Array.Empty<BmuListItemViewModel>(),
                Lookups = lookups?.Data ?? new AdminLookupDataViewModel(),
                Form = form,
                SuccessMessage = success,
                ErrorMessage = error
            };
        }
    }
}
