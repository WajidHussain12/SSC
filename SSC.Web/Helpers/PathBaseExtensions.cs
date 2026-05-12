using Microsoft.AspNetCore.Http;

namespace SSC.Web.Helpers
{
    /// <summary>
    /// Single source of truth for prefixing root-relative paths with the current
    /// request's <see cref="HttpRequest.PathBase"/>.
    ///
    /// Why this exists:
    /// When the Web app is hosted under an IIS sub-application (e.g. /SRTWEB),
    /// ASP.NET Core's IIS Integration auto-sets <c>Request.PathBase = "/SRTWEB"</c>
    /// and <c>Request.Path = "/Auth/Login"</c>. Tag helpers (<c>asp-controller</c>,
    /// <c>asp-action</c>) and <see cref="Microsoft.AspNetCore.Mvc.IUrlHelper"/>
    /// auto-prepend the path base, but plain <c>Redirect("/Admin/Dashboard")</c>
    /// does NOT — the browser then jumps to the server root and IIS returns 404.
    /// All controllers should use these helpers instead of crafting strings by hand.
    /// </summary>
    public static class PathBaseExtensions
    {
        /// <summary>
        /// Returns <paramref name="path"/> prefixed with <c>Request.PathBase</c>
        /// when needed so the browser stays inside the IIS sub-application.
        /// Pass-through for empty, absolute, protocol-relative, or already-prefixed paths.
        /// </summary>
        public static string ToAppPath(this HttpRequest request, string? path)
        {
            var pathBase = request.PathBase.HasValue ? request.PathBase.Value! : string.Empty;

            if (string.IsNullOrEmpty(path))
            {
                return string.IsNullOrEmpty(pathBase) ? "/" : pathBase + "/";
            }

            // Absolute URL ("http://...", "https://..." or protocol-relative "//host/...") — leave it.
            if (path.StartsWith("//", System.StringComparison.Ordinal) ||
                path.Contains("://", System.StringComparison.Ordinal))
            {
                return path;
            }

            // Already app-relative (no leading slash) — leave it; IUrlHelper handles it.
            if (!path.StartsWith('/'))
            {
                return path;
            }

            // Hosted at root (no PathBase) — nothing to prepend.
            if (string.IsNullOrEmpty(pathBase))
            {
                return path;
            }

            // Already prefixed (someone passed "/SRTWEB/...") — don't double it.
            if (path.StartsWith(pathBase + "/", System.StringComparison.OrdinalIgnoreCase) ||
                path.Equals(pathBase, System.StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            return pathBase + path;
        }

        /// <summary>
        /// Returns <c>Request.PathBase + Request.Path + (extraQuery ?? Request.QueryString)</c>.
        /// Use when redirecting back to the current page (e.g. after a failed export).
        /// </summary>
        public static string CurrentAppUrl(this HttpRequest request, QueryString? extraQuery = null)
        {
            var pathBase = request.PathBase.HasValue ? request.PathBase.Value : string.Empty;
            var path = request.Path.HasValue ? request.Path.Value : string.Empty;
            var query = extraQuery ?? request.QueryString;
            return $"{pathBase}{path}{query}";
        }
    }
}
