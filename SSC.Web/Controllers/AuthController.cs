using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Helpers;
using SSC.Web.Models;
using SSC.Web.Models.Auth;
using SSC.Web.Services;

namespace SSC.Web.Controllers
{
    public sealed class AuthController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public AuthController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Redirect(Request.ToAppPath(GetDashboardRouteFromClaims()));
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/login")
            {
                Content = JsonContent.Create(new LoginApiRequest
                {
                    Email = model.Email,
                    Password = model.Password
                })
            };

            using var response = await _apiClient.SendAsync(request, cancellationToken);
            var apiResult = await response.Content
                .ReadFromJsonAsync<ApiResult<LoginApiResponse>>(cancellationToken);

            if (apiResult?.Success != true || apiResult.Data is null)
            {
                ModelState.AddModelError(string.Empty, apiResult?.Message ?? "Invalid email or password.");
                return View(model);
            }

            await SignInAsync(apiResult.Data);

            var destination = IsLocalDashboardRoute(model.ReturnUrl)
                ? model.ReturnUrl!
                : apiResult.Data.DefaultDashboardRoute;

            return Redirect(Request.ToAppPath(destination));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");

            try
            {
                using var _ = await _apiClient.SendAsync(request, cancellationToken);
            }
            catch
            {
                // Local sign-out should still succeed if the stateless API token is already expired.
            }

            HttpContext.Session.Remove(AuthSessionKeys.AccessToken);
            HttpContext.Session.Remove(AuthSessionKeys.TokenExpiresAt);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task SignInAsync(LoginApiResponse response)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, response.UserId.ToString()),
                new(ClaimTypes.Name, response.FullName),
                new(ClaimTypes.Email, response.Email),
                new("DefaultDashboardRoute", response.DefaultDashboardRoute)
            };

            claims.AddRange(response.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            HttpContext.Session.SetString(AuthSessionKeys.AccessToken, response.Token);
            HttpContext.Session.SetString(AuthSessionKeys.TokenExpiresAt, response.ExpiresAt.ToString("O"));

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = response.ExpiresAt
                });
        }

        private string GetDashboardRouteFromClaims()
        {
            return User.FindFirstValue("DefaultDashboardRoute") ?? "/Home/Index";
        }

        private bool IsLocalDashboardRoute(string? returnUrl)
        {
            return !string.IsNullOrWhiteSpace(returnUrl) &&
                   Url.IsLocalUrl(returnUrl) &&
                   returnUrl.Contains("/Dashboard", StringComparison.OrdinalIgnoreCase);
        }
    }
}
