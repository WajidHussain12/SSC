using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Admin;
using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public sealed class RolesController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public RolesController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<RoleAccessViewModel>>>(
                "api/admin/access/roles",
                cancellationToken);

            return View(result?.Data ?? Array.Empty<RoleAccessViewModel>());
        }
    }
}
