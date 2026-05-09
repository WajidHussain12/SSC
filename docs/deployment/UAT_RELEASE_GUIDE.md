# UAT Release Guide

## Scope
This guide prepares the SSC API and Web applications for a UAT or live-style release. It does not include database destructive actions, production secret values, or real SMS/WhatsApp provider activation.

## Required API Environment Variables
- `ConnectionStrings__SSC_ConnectionString = Server=***;Port=3306;Database=***;User=***;Password=***;`
- `JwtSettings__Key = ***`
- `JwtSettings__Issuer = SSC.API`
- `JwtSettings__Audience = SSC.Clients`
- `JwtSettings__DurationInMinutes = 60`
- `SeedSettings__RunOnStartup = false`
- `FileStorageSettings__RootPath = <absolute-or-hosted-upload-root>`
- `FileStorageSettings__LabReportsPath = lab-reports`
- `FileStorageSettings__MaxFileSizeMb = 10`
- `NotificationSettings__SmsEnabled = false`
- `NotificationSettings__WhatsAppEnabled = false`
- `NotificationSettings__TestMode = true`

## Optional Future Provider Variables
- `NotificationSettings__ProviderName`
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

Keep `TestMode=true` until provider credentials, sandbox number, templates, and report link/PDF delivery rules are approved.

## Required Web Configuration
- `Api__BaseUrl = <API base URL>`
- `ASPNETCORE_ENVIRONMENT = UAT` or `Production`
- Cookie/auth settings should remain secure for HTTPS hosting.

## Release Steps
1. Confirm database backup exists.
2. Confirm publish folders are copied to the target server.
3. Configure API environment variables without storing secrets in source files.
4. Configure Web API base URL.
5. Create upload and log folders.
6. Grant app pool identity read/write permission to uploads and logs.
7. Start API site and Web site.
8. Run post-deployment smoke test.

## Verification
- Web root redirects to `/Auth/Login` when logged out.
- Admin login works.
- `/Admin/Dashboard` loads.
- Dynamic menu renders.
- API protected endpoints return 401 without a token.
- File upload validation rejects missing or unsupported files.
- Logs do not contain passwords, JWTs, or full connection strings.

## Phase 18 Advanced Feature Checks
- Confirm `/hubs/status` is routed to the API if SignalR browser updates are enabled.
- Keep dashboard pages usable if SignalR is unavailable.
- Validate CSV exports from at least one Admin report.
- Validate scanner pages on the client target devices; unsupported camera browsers should fall back to manual entry.
- Keep `NotificationRetrySettings__Enabled=false` unless provider retry policy is approved.
