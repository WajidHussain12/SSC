namespace SSC.Application.ResultPattern
{
    public class Result
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

        public int StatusCode { get; init; }

        public static Result Ok(string message = "Request completed successfully.", int statusCode = 200)
        {
            return new Result
            {
                Success = true,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static Result Fail(
            string message,
            IEnumerable<string>? errors = null,
            int statusCode = 400)
        {
            return new Result
            {
                Success = false,
                Message = message,
                Errors = errors?.ToArray() ?? Array.Empty<string>(),
                StatusCode = statusCode
            };
        }
    }

    public sealed class Result<T> : Result
    {
        public T? Data { get; init; }

        public static Result<T> Ok(
            T? data,
            string message = "Request completed successfully.",
            int statusCode = 200)
        {
            return new Result<T>
            {
                Success = true,
                Message = message,
                StatusCode = statusCode,
                Data = data
            };
        }

        public static new Result<T> Fail(
            string message,
            IEnumerable<string>? errors = null,
            int statusCode = 400)
        {
            return new Result<T>
            {
                Success = false,
                Message = message,
                Errors = errors?.ToArray() ?? Array.Empty<string>(),
                StatusCode = statusCode
            };
        }
    }
}
