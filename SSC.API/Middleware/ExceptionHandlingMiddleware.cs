using FluentValidation;
using SSC.Application.ResultPattern;

namespace SSC.API.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException exception)
            {
                var errors = exception.Errors
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToArray();

                await WriteErrorAsync(
                    context,
                    Result<object>.Fail("Validation failed.", errors, StatusCodes.Status400BadRequest));
            }
            catch (UnauthorizedAccessException exception)
            {
                _logger.LogWarning(exception, "Unauthorized request blocked.");

                await WriteErrorAsync(
                    context,
                    Result<object>.Fail(
                        "Unauthorized.",
                        new[] { exception.Message },
                        StatusCodes.Status401Unauthorized));
            }
            catch (KeyNotFoundException exception)
            {
                await WriteErrorAsync(
                    context,
                    Result<object>.Fail(
                        "Resource was not found.",
                        new[] { exception.Message },
                        StatusCodes.Status404NotFound));
            }
            catch (InvalidOperationException exception)
            {
                await WriteErrorAsync(
                    context,
                    Result<object>.Fail(
                        "Invalid operation.",
                        new[] { exception.Message },
                        StatusCodes.Status400BadRequest));
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled API exception.");

                await WriteErrorAsync(
                    context,
                    Result<object>.Fail(
                        "An unexpected error occurred.",
                        new[] { "Please contact support if the issue continues." },
                        StatusCodes.Status500InternalServerError));
            }
        }

        private static Task WriteErrorAsync(HttpContext context, Result<object> result)
        {
            context.Response.StatusCode = result.StatusCode;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsJsonAsync(result);
        }
    }
}
