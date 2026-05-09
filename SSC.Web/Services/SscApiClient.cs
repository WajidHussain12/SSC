using System.Net;
using System.Net.Http.Json;

namespace SSC.Web.Services
{
    public sealed class SscApiClient : ISscApiClient
    {
        private readonly HttpClient _httpClient;

        public SscApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TResponse?> GetAsync<TResponse>(
            string requestUri,
            CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            EnsureSuccessOrThrow(response);

            return await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken);
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string requestUri,
            TRequest request,
            CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync(
                requestUri,
                request,
                cancellationToken);
            EnsureSuccessOrThrow(response);

            return await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken);
        }

        public Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken = default)
        {
            return _httpClient.SendAsync(request, cancellationToken);
        }

        /// <summary>
        /// Throws <see cref="ApiUnauthorizedException"/> on 401/403 so the middleware
        /// can redirect to the login page. All other non-success codes still throw
        /// <see cref="HttpRequestException"/>.
        /// </summary>
        private static void EnsureSuccessOrThrow(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new ApiUnauthorizedException(
                    $"API returned {(int)response.StatusCode} ({response.StatusCode}).");
            }

            response.EnsureSuccessStatusCode();
        }
    }
}
