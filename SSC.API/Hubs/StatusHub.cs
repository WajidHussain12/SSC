using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SSC.Domain.Constants;

namespace SSC.API.Hubs
{
    [Authorize]
    public sealed class StatusHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            if (user is not null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.User(UserId(user)));

                foreach (var role in user.FindAll(ClaimTypes.Role).Select(claim => claim.Value))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.Role(role));
                }

                if (user.IsInRole(SystemRoles.Admin))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.Admin);
                }

                if (user.IsInRole(SystemRoles.ProjectManager))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.ProjectManagers);
                }
            }

            await base.OnConnectedAsync();
        }

        private static string UserId(ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
    }

    public static class RealtimeGroups
    {
        public const string Admin = "role:Admin";
        public const string ProjectManagers = "role:ProjectManager";

        public static string Role(string role) => $"role:{role}";

        public static string User(string userId) => $"user:{userId}";

        public static string Bmu(Guid bmuId) => $"bmu:{bmuId:N}";

        public static string Laboratory(Guid laboratoryId) => $"lab:{laboratoryId:N}";

        public static string Rider(Guid riderId) => $"rider:{riderId:N}";
    }
}
