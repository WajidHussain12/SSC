using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using SSC.Web.Helpers;
using SSC.Web.Options;
using SSC.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// HTTPS posture is config-driven so the same publish bundle works on both
// HTTP-only intranet IIS sites and TLS-bound public sites.
//   Hosting:RequireHttps = false (default) → cookies follow request scheme,
//                                            no UseHttpsRedirection / UseHsts.
//   Hosting:RequireHttps = true            → cookies are Secure, HTTPS forced.
var requireHttps = builder.Configuration.GetValue("Hosting:RequireHttps", false);
var cookieSecurePolicy = requireHttps
    ? CookieSecurePolicy.Always
    : CookieSecurePolicy.SameAsRequest;

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromHours(8);
});
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.SlidingExpiration = true;
    });

builder.Services.Configure<ApiClientOptions>(
    builder.Configuration.GetSection(ApiClientOptions.SectionName));

builder.Services.AddTransient<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<ISscApiClient, SscApiClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<ApiClientOptions>>().Value;

    // Always end the BaseAddress with '/' so HttpClient correctly preserves
    // the IIS sub-application path (e.g. http://172.16.0.13/SRTAPI/) when
    // combined with relative URLs like "api/auth/login". Without the trailing
    // slash, .NET's URI resolver drops the last segment ("SRTAPI") and the
    // request silently goes to http://172.16.0.13/api/auth/login → 404.
    var baseUrl = options.BaseUrl?.Trim();
    if (string.IsNullOrEmpty(baseUrl))
    {
        throw new InvalidOperationException("API base URL is not configured.");
    }
    if (!baseUrl.EndsWith('/'))
    {
        baseUrl += "/";
    }

    if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseAddress))
    {
        throw new InvalidOperationException("API base URL is not configured correctly.");
    }

    client.BaseAddress = baseAddress;
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
})
.AddHttpMessageHandler<ApiBearerTokenHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    if (requireHttps)
    {
        app.UseHsts();
    }
}

if (requireHttps)
{
    app.UseHttpsRedirection();
}

app.Use(async (context, next) =>
{
    context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
    context.Response.Headers.TryAdd("X-Frame-Options", "DENY");
    context.Response.Headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.TryAdd("Content-Security-Policy", "frame-ancestors 'none'");

    await next();
});

app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Redirect to login when the API returns 401/403 (session expired or not logged in)
// Placed after UseSession/UseAuthentication so session and auth are available.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ApiUnauthorizedException)
    {
        context.Session.Remove(AuthSessionKeys.AccessToken);
        context.Session.Remove(AuthSessionKeys.TokenExpiresAt);
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // PathBaseExtensions keeps us inside the IIS sub-application (e.g. /SRTWEB) when present.
        var returnUrl = context.Request.CurrentAppUrl();
        var loginUrl = context.Request.ToAppPath("/Auth/Login");
        context.Response.Redirect($"{loginUrl}?returnUrl={Uri.EscapeDataString(returnUrl)}");
    }
});

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
