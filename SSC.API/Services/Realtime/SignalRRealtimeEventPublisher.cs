using Microsoft.AspNetCore.SignalR;
using SSC.API.Hubs;
using SSC.Application.Features.Realtime;
using SSC.Application.Interfaces.Realtime;

namespace SSC.API.Services.Realtime
{
    public sealed class SignalRRealtimeEventPublisher : IRealtimeEventPublisher
    {
        private readonly IHubContext<StatusHub> _hubContext;

        public SignalRRealtimeEventPublisher(IHubContext<StatusHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task PublishAsync(StatusEventDto statusEvent, CancellationToken cancellationToken = default)
        {
            var tasks = new List<Task>
            {
                _hubContext.Clients.Group(RealtimeGroups.Admin)
                    .SendAsync("statusChanged", statusEvent, cancellationToken),
                _hubContext.Clients.Group(RealtimeGroups.ProjectManagers)
                    .SendAsync("statusChanged", statusEvent, cancellationToken)
            };

            if (statusEvent.UserId.HasValue)
            {
                tasks.Add(_hubContext.Clients.Group(RealtimeGroups.User(statusEvent.UserId.Value.ToString()))
                    .SendAsync("statusChanged", statusEvent, cancellationToken));
            }

            if (statusEvent.BmuId.HasValue)
            {
                tasks.Add(_hubContext.Clients.Group(RealtimeGroups.Bmu(statusEvent.BmuId.Value))
                    .SendAsync("statusChanged", statusEvent, cancellationToken));
            }

            if (statusEvent.LaboratoryId.HasValue)
            {
                tasks.Add(_hubContext.Clients.Group(RealtimeGroups.Laboratory(statusEvent.LaboratoryId.Value))
                    .SendAsync("statusChanged", statusEvent, cancellationToken));
            }

            if (statusEvent.RiderId.HasValue)
            {
                tasks.Add(_hubContext.Clients.Group(RealtimeGroups.Rider(statusEvent.RiderId.Value))
                    .SendAsync("statusChanged", statusEvent, cancellationToken));
            }

            await Task.WhenAll(tasks);
        }
    }
}
