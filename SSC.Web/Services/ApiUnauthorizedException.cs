namespace SSC.Web.Services
{
    /// <summary>
    /// Thrown when the API returns 401 Unauthorized or 403 Forbidden,
    /// indicating the user's session token is missing, expired, or invalid.
    /// </summary>
    public sealed class ApiUnauthorizedException : Exception
    {
        public ApiUnauthorizedException(string message) : base(message)
        {
        }

        public ApiUnauthorizedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
