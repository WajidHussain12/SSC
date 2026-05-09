namespace SSC.Application.Interfaces.Security
{
    public interface IUserPermissionService
    {
        Task<bool> HasPermissionAsync(
            Guid userId,
            string permissionCode,
            string? screenCode = null,
            CancellationToken cancellationToken = default);
    }
}
