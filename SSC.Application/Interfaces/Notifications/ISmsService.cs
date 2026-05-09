namespace SSC.Application.Interfaces.Notifications
{
    public interface ISmsService
    {
        Task<NotificationProviderResult> SendAsync(
            SmsNotificationRequest request,
            CancellationToken cancellationToken = default);
    }
}
