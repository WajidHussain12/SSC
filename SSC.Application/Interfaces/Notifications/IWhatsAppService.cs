namespace SSC.Application.Interfaces.Notifications
{
    public interface IWhatsAppService
    {
        Task<NotificationProviderResult> SendAsync(
            WhatsAppNotificationRequest request,
            CancellationToken cancellationToken = default);
    }
}
