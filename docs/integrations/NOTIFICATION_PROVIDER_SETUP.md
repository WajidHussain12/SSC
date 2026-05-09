# Notification Provider Setup

## Required Provider Details
- SMS API URL.
- SMS API key or token.
- SMS sender ID.
- WhatsApp API URL.
- WhatsApp API key or token.
- WhatsApp sender ID or phone number.
- WhatsApp template name if the provider requires approved templates.
- Media upload/link rules if the provider supports PDF delivery.
- Rate limits and retry policy.
- Allowed server IPs.
- Approved sandbox/test number.

## Environment Variables
- `NotificationSettings__SmsEnabled`
- `NotificationSettings__WhatsAppEnabled`
- `NotificationSettings__ProviderName`
- `NotificationSettings__TestMode`
- `NotificationSettings__SmsApiUrl`
- `NotificationSettings__SmsApiKey`
- `NotificationSettings__SmsSenderId`
- `NotificationSettings__SmsTimeoutSeconds`
- `NotificationSettings__WhatsAppApiUrl`
- `NotificationSettings__WhatsAppApiKey`
- `NotificationSettings__WhatsAppSenderId`
- `NotificationSettings__WhatsAppTimeoutSeconds`
- `NotificationSettings__WhatsAppTemplateName`
- `NotificationSettings__ReportDownloadBaseUrl`
- `NotificationSettings__RetryCount`
- `NotificationSettings__RetryDelaySeconds`

## TestMode
When `TestMode=true`, the application does not call the real provider. Notification log records are created and then marked safe/skipped with a TestMode response. Use this for UAT and provider configuration checks.

## Disabled Providers
When a provider is disabled, finalization still succeeds and the related notification log is marked skipped. This protects lab report finalization from provider outages or missing configuration.

## Provider Enabled Without Configuration
If a provider is enabled but URL/key configuration is missing, the send attempt fails safely and the notification log is marked failed. Secret values are never printed.

## How To Test
1. Configure TestMode first.
2. Finalize a lab report.
3. Verify SMS and WhatsApp logs were created.
4. Verify logs are skipped in TestMode.
5. Disable TestMode only with approved sandbox provider credentials.
6. Send to an approved test number.
7. Verify provider response summary and log status.

## Common Failures
- Invalid recipient number.
- Unauthorized provider key/token.
- Provider rate limit.
- WhatsApp template not approved.
- Media upload unsupported.
- Provider timeout.

## Security Notes
- Do not store provider keys in committed files.
- Do not paste provider responses containing patient data into tickets.
- Do not expose PDF physical file paths.
- Use a report link only when the client approves the access model.
