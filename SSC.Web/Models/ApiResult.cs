namespace SSC.Web.Models
{
    public sealed class ApiResult<T>
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

        public int StatusCode { get; init; }

        public T? Data { get; init; }
    }
}
