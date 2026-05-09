# Production Deployment Configuration

Production and UAT secrets must be supplied through environment variables, IIS/app pool variables, user-secrets for local development, or an approved secret manager. Do not place real secrets in source-controlled config files.

## Required API Configuration
```text
ConnectionStrings__SSC_ConnectionString=Server=***;Port=3306;Database=***;User=***;Password=***;
JwtSettings__Key=***
JwtSettings__Issuer=SSC.API
JwtSettings__Audience=SSC.Clients
JwtSettings__DurationInMinutes=60
SeedSettings__RunOnStartup=false
FileStorageSettings__RootPath=***
FileStorageSettings__LabReportsPath=lab-reports
FileStorageSettings__MaxFileSizeMb=10
NotificationSettings__SmsEnabled=false
NotificationSettings__WhatsAppEnabled=false
NotificationSettings__TestMode=true
```

## Optional Notification Provider Configuration
```text
NotificationSettings__ProviderName=
NotificationSettings__SmsApiUrl=
NotificationSettings__SmsApiKey=***
NotificationSettings__SmsSenderId=
NotificationSettings__SmsTimeoutSeconds=30
NotificationSettings__WhatsAppApiUrl=
NotificationSettings__WhatsAppApiKey=***
NotificationSettings__WhatsAppSenderId=
NotificationSettings__WhatsAppTimeoutSeconds=30
NotificationSettings__WhatsAppTemplateName=
NotificationSettings__ReportDownloadBaseUrl=
NotificationSettings__RetryCount=2
NotificationSettings__RetryDelaySeconds=3
```

## Required Web Configuration
```text
Api__BaseUrl=https://api-host.example
ASPNETCORE_ENVIRONMENT=Production
```

## Hosting Notes
- Publish `SSC.API` and `SSC.Web` separately.
- Use HTTPS for both API and Web.
- Configure upload and log folders outside the source repository.
- Grant write permission only to the application identity for uploads/logs.
- Keep Swagger enabled only in development unless separately protected.

## Verification
1. API starts without placeholder configuration errors.
2. Web can reach the configured API base URL.
3. Admin login succeeds.
4. Dashboard loads.
5. File upload validation works.
6. Logs do not expose secrets.
7. Notification logs are created/skipped/sent according to provider configuration.

## Phase 18 Advanced Configuration

### SignalR

- Ensure the API hub path `/hubs/status` is routed to SSC.API.
- If Web and API use different origins, configure `Cors:AllowedOrigins` and use an approved secure token strategy.
- Multi-server deployments require a SignalR backplane before scale-out.

### Report Exports

- `ReportExportSettings__MaxRows` controls maximum CSV rows.
- `ReportExportSettings__DefaultDateRangeDays` controls default export lookback.

### Notification Retry

- `NotificationRetrySettings__Enabled=false` by default.
- Keep automatic retry disabled until provider rate limits and patient notification policy are approved.
