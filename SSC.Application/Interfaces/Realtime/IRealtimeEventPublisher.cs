using SSC.Application.Features.Realtime;

namespace SSC.Application.Interfaces.Realtime
{
    public interface IRealtimeEventPublisher
    {
        Task PublishAsync(StatusEventDto statusEvent, CancellationToken cancellationToken = default);
    }
}
