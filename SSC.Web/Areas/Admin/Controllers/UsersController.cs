using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Admin;
using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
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
            var users = await _apiClient.GetAsync<ApiResult<IReadOnlyList<UserListItemViewModel>>>(
                "api/admin/users",
                cancellationToken);

            return View(users?.Data ?? Array.Empty<UserListItemViewModel>());
        }
    }
}
