namespace SSC.Web.Services
{
    public interface ISscApiClient
    {
        Task<TResponse?> GetAsync<TResponse>(
            string requestUri,
            CancellationToken cancellationToken = default);

        Task<TResponse?> PostAsync<TRequest, TResponse>(
            string requestUri,
            TRequest request,
            CancellationToken cancellationToken = default);

        Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken = default);
    }
}
