using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Navigation;
using SSC.Web.Services;

namespace SSC.Web.ViewComponents
{
    public sealed class NavigationViewComponent : ViewComponent
    {
        private readonly ISscApiClient _apiClient;

        public NavigationViewComponent(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (UserClaimsPrincipal.Identity?.IsAuthenticated != true)
            {
                return View(Array.Empty<NavigationMenuItemViewModel>());
            }

            try
            {
                var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<NavigationMenuItemViewModel>>>(
                    "api/navigation/menu");

                return View(result?.Data ?? Array.Empty<NavigationMenuItemViewModel>());
            }
            catch
            {
                return View(Array.Empty<NavigationMenuItemViewModel>());
            }
        }
    }
}
