using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SSC.Application.Interfaces.Notifications;
using SSC.Persistence.Options;

namespace SSC.Persistence.Services.Notifications
{
    public sealed class SmsProviderService : ISmsService
    {
        private readonly HttpClient _httpClient;
        private readonly NotificationSettings _settings;

        public SmsProviderService(
            HttpClient httpClient,
            IOptions<NotificationSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public async Task<NotificationProviderResult> SendAsync(
            SmsNotificationRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!_settings.SmsEnabled)
            {
                return NotificationProviderResult.Skip("SMS provider disabled.");
            }

            if (_settings.TestMode)
            {
                return NotificationProviderResult.Skip("SMS provider TestMode enabled; no real send attempted.");
            }

            if (!IsValidRecipient(request.Recipient))
            {
                return NotificationProviderResult.Fail("SMS recipient is missing or invalid.", "InvalidRecipient");
            }

            if (string.IsNullOrWhiteSpace(_settings.SmsApiUrl) ||
                string.IsNullOrWhiteSpace(_settings.SmsApiKey))
            {
                return NotificationProviderResult.Fail("SMS provider is enabled but URL/key configuration is missing.", "MissingConfiguration");
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Max(5, _settings.SmsTimeoutSeconds)));

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _settings.SmsApiUrl)
            {
                Content = JsonContent.Create(new
                {
                    to = NormalizePakistaniNumber(request.Recipient),
                    message = request.Message,
                    senderId = _settings.SmsSenderId,
                    referenceId = request.ReferenceId ?? request.NotificationLogId.ToString()
                })
            };

            httpRequest.Headers.TryAddWithoutValidation("Authorization", $"Bearer {_settings.SmsApiKey}");

            try
            {
                using var response = await _httpClient.SendAsync(httpRequest, timeoutCts.Token);
                var responseSummary = $"{(int)response.StatusCode} {response.ReasonPhrase}".Trim();
                if (!response.IsSuccessStatusCode)
                {
                    return NotificationProviderResult.Fail($"SMS provider returned {responseSummary}.", "ProviderHttpFailure");
                }

                return NotificationProviderResult.Sent("SMS provider accepted the message.", providerStatus: responseSummary);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return NotificationProviderResult.Fail("SMS provider request timed out.", "Timeout");
            }
            catch (HttpRequestException)
            {
                return NotificationProviderResult.Fail("SMS provider request failed.", "HttpRequestFailed");
            }
        }

        private static bool IsValidRecipient(string recipient)
        {
            var digits = new string((recipient ?? string.Empty).Where(char.IsDigit).ToArray());
            return digits.Length is >= 10 and <= 13;
        }

        private static string NormalizePakistaniNumber(string recipient)
        {
            var digits = new string((recipient ?? string.Empty).Where(char.IsDigit).ToArray());
            if (digits.StartsWith("0", StringComparison.Ordinal) && digits.Length == 11)
            {
                return $"92{digits[1..]}";
            }

            return digits;
        }
    }
}
