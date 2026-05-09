namespace SSC.Web.Models.Auth
{
    public sealed class LoginApiRequest
    {
        public string Email { get; init; } = string.Empty;

        public string Password { get; init; } = string.Empty;
    }
}
