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
    public sealed class LaboratoriesController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public LaboratoriesController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await BuildPageAsync(new SaveLaboratoryViewModel(), null, null, cancellationToken));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SaveLaboratoryViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(await BuildPageAsync(model, null, "Please correct the highlighted fields.", cancellationToken));
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/admin/laboratories")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<LaboratoryListItemViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return View(await BuildPageAsync(new SaveLaboratoryViewModel(), "Laboratory saved successfully.", null, cancellationToken));
            }

            return View(await BuildPageAsync(model, null, result?.Message ?? "Laboratory could not be saved.", cancellationToken));
        }

        private async Task<MasterManagementPageViewModel<LaboratoryListItemViewModel, SaveLaboratoryViewModel>> BuildPageAsync(
            SaveLaboratoryViewModel form,
            string? success,
            string? error,
            CancellationToken cancellationToken)
        {
            var items = await _apiClient.GetAsync<ApiResult<IReadOnlyList<LaboratoryListItemViewModel>>>(
                "api/admin/laboratories",
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);

            return new MasterManagementPageViewModel<LaboratoryListItemViewModel, SaveLaboratoryViewModel>
            {
                Title = "Laboratory Management",
                Description = "Register and maintain laboratories receiving BMU samples.",
                FormAction = "Index",
                Items = items?.Data ?? Array.Empty<LaboratoryListItemViewModel>(),
                Lookups = lookups?.Data ?? new AdminLookupDataViewModel(),
                Form = form,
                SuccessMessage = success,
                ErrorMessage = error
            };
        }
    }
}
