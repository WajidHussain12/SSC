namespace SSC.Web.Options
{
    /// <summary>
    /// All API URLs are read from this single section in appsettings.json so that
    /// any environment change (dev, staging, intranet, production) only edits config.
    /// </summary>
    public sealed class ApiClientOptions
    {
        public const string SectionName = "Api";

        /// <summary>
        /// Absolute base URL of the SSC.API. SHOULD end with a trailing '/' so
        /// HttpClient correctly preserves the IIS sub-application path
        /// (e.g. <c>http://172.16.0.13/SRTAPI/</c>) when combining with relative URLs.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Relative path of the SignalR status hub on the API server.
        /// Defaults to <c>hubs/status</c> to match <c>app.MapHub&lt;StatusHub&gt;("/hubs/status")</c>.
        /// </summary>
        public string HubPath { get; set; } = "hubs/status";

        /// <summary>
        /// Convenience: full hub URL the browser SignalR client connects to.
        /// </summary>
        public string HubUrl => Combine(BaseUrl, HubPath);

        private static string Combine(string baseUrl, string relative)
        {
            if (string.IsNullOrEmpty(baseUrl)) return relative ?? string.Empty;
            if (string.IsNullOrEmpty(relative)) return baseUrl;
            return baseUrl.TrimEnd('/') + "/" + relative.TrimStart('/');
        }
    }
}
