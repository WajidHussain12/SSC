# IIS Hosting Setup

## Prerequisites
- .NET 8 Hosting Bundle installed.
- IIS enabled with ASP.NET Core Module.
- MySQL connectivity from the app server to the database server.
- Firewall or remote MySQL whitelist configured for the app server.
- HTTPS certificate available for the Web and API bindings.

## App Pools
- Create one app pool for `SSC.API`.
- Create one app pool for `SSC.Web`.
- Use "No Managed Code" for ASP.NET Core hosted apps.
- Assign an identity that can read/execute publish folders.
- Grant write access only to upload and log folders.

## Sites
- API site binding: `<api-host-placeholder>`.
- Web site binding: `<web-host-placeholder>`.
- Use HTTPS bindings for UAT/live.
- If a reverse proxy is used, preserve scheme/host forwarding.

## Folder Permissions
- API publish folder: read/execute.
- Web publish folder: read/execute.
- Upload root: read/write for API app pool identity.
- Logs folder: read/write for both app pools if file logging is enabled.

## Environment Variables
Set environment variables at the server, app pool, IIS configuration, or `web.config` level. Do not store real secrets in committed `appsettings.json` files.

## Health Check
1. API starts without configuration errors.
2. Web starts and can call the API.
3. Login works.
4. Dashboard loads.
5. Upload path is writable.
6. Logs do not reveal secrets.
