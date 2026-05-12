# IIS Deployment Quick Start

This walks you through deploying **SSC.API** and **SSC.Web** to an IIS box from a fresh `publish` output produced by `publish.bat`.

> Detailed background, troubleshooting and rollback information lives in [`IIS_HOSTING_SETUP.md`](IIS_HOSTING_SETUP.md). This file is the day-to-day cheat sheet.

---

## 1. One-time prerequisites on the IIS server

| Component | Why | Where to get it |
|---|---|---|
| **IIS** with the **Web Server (IIS)** role | Hosts the apps | Server Manager → Add Roles |
| **WebSocket Protocol** sub-feature | Required for the API's SignalR `/hubs/status` hub | Server Manager → IIS → Application Development → WebSocket Protocol |
| **.NET 8 ASP.NET Core Hosting Bundle** | Provides the `AspNetCoreModuleV2` IIS module + the runtime | <https://dotnet.microsoft.com/download/dotnet/8.0> → "ASP.NET Core Runtime 8.0.x → Hosting Bundle" |
| **URL Rewrite Module** *(optional)* | Only if you plan to add HTTP→HTTPS redirect rules at IIS level | <https://www.iis.net/downloads/microsoft/url-rewrite> |

After installing the Hosting Bundle, restart IIS once:

```powershell
net stop was /y
net start w3svc
```

---

## 2. Build the publish bundles

From the repo root (`C:\Users\Ri Traders\Desktop\SRT Backend\SSC`):

```cmd
publish.bat
```

You'll get:

```
publish\
├── api\        ← copy this to the API site root on the server
└── web\        ← copy this to the Web site root on the server
```

The script publishes framework-dependent (Hosting Bundle is required on the server) for `win-x64` and forces `EnvironmentName=Production`.

---

## 3. Lay out the IIS sites

Recommended folder layout on the server:

```
C:\inetpub\srt-api\          ← contents of publish\api
C:\inetpub\srt-web\          ← contents of publish\web
```

For each site:

1. **App Pool** — Create one app pool per site (e.g. `srt-api-pool`, `srt-web-pool`).
   * .NET CLR version: **No Managed Code** (the apps run via `AspNetCoreModuleV2`, not via the .NET Framework CLR)
   * Identity: a service account that has read/execute on the site folder and read/write on `logs\` + the API's `uploads\` folder
   * Managed pipeline: Integrated
2. **Site** — Add a new site pointing at the folder above and bind it to the desired hostname / port.
3. **HTTPS** — Bind a TLS certificate (the apps issue `UseHttpsRedirection`, so an HTTPS binding must exist or browsers will get a redirect loop).

---

## 4. Server-side configuration

### `appsettings.Production.json` (API)

Edit on the server — `publish.bat` ships a template; fill in the real values:

```jsonc
{
  "ConnectionStrings": {
    "SSC_ConnectionString": "Server=...;Database=...;User=...;Password=...;Allow User Variables=True;SslMode=none;"
  },
  "JwtSettings": {
    "Key": "<generate-a-64-char-random-secret>",
    "Issuer": "SSC.API",
    "Audience": "SSC.Clients",
    "DurationInMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": [ "https://srt-web.your-domain.com", "https://srt-mobile.your-domain.com" ]
  },
  "GoogleMaps": { "ServerApiKey": "<office-key-when-available>", "WebApiKey": "<office-key>" }
}
```

### `appsettings.Production.json` (Web)

```jsonc
{
  "Hosting": { "RequireHttps": false },
  "Api": { "BaseUrl": "http://172.16.0.13/SRTAPI" }
}
```

> Both apps load `appsettings.Production.json` automatically because the published `web.config` sets `ASPNETCORE_ENVIRONMENT=Production`.

### HTTP-only intranet vs HTTPS public

`Hosting:RequireHttps` is the single switch that controls cookie + redirect posture:

| Scenario | `Hosting:RequireHttps` | Effect |
|---|---|---|
| HTTP intranet (e.g. `http://172.16.0.13/SRTWEB`) | **`false`** | Cookies use `SameAsRequest`; no `UseHsts` / `UseHttpsRedirection`. Required for HTTP intranet — otherwise the browser drops Secure cookies and the user can't log in. |
| HTTPS public site | `true` | Cookies are `Secure`-only, HSTS enabled, HTTP→HTTPS redirect enabled. |

The published `appsettings.Production.json` defaults to `false` so HTTP intranet works out of the box — flip it once you bind a TLS certificate.

### Folder permissions (one-time)

For the **API** site only, the App Pool identity needs:

* `read + execute` on the site root
* `modify` on `<api-root>\logs` (stdout / IIS logs)
* `modify` on `<api-root>\uploads` (lab-report file storage)

```powershell
$pool = "IIS AppPool\srt-api-pool"
icacls "C:\inetpub\srt-api"          /grant "${pool}:(OI)(CI)RX"
icacls "C:\inetpub\srt-api\logs"     /grant "${pool}:(OI)(CI)M"
icacls "C:\inetpub\srt-api\uploads"  /grant "${pool}:(OI)(CI)M"
```

---

## 5. First-run sanity checks

| Check | Expected |
|---|---|
| `https://<api-host>/swagger` | Swagger UI loads (only when `ASPNETCORE_ENVIRONMENT=Development`; in Production this 404s — that's normal) |
| `https://<api-host>/api/auth/login` | Returns `400 Bad Request` for an empty body — proves the pipeline is alive |
| `https://<web-host>/` | Web home page renders |
| Web → API call (login) | A successful login on the Web app ends up in the API stdout log |
| WebSocket | Open browser dev-tools → Network → WS; look for a 101 upgrade on `/hubs/status` |
| `<api-root>\logs\stdout_*.log` | Empty when healthy; populated only after enabling stdout logging for diagnostics |

---

## 6. Troubleshooting cheat sheet

| Symptom | Likely cause | Fix |
|---|---|---|
| **HTTP 500.19 — 0x80070021 on `<webSocket>`** | The `system.webServer/webSocket` section is locked at the IIS server level (default). Our `web.config` no longer ships this element; if your bundle still has it, redeploy from the latest `publish.bat`. To keep an explicit override, an admin can run once on the server: `%windir%\system32\inetsrv\appcmd unlock config -section:system.webServer/webSocket` |
| **HTTP 500.30 / 500.31** at startup | Hosting Bundle missing or wrong version | Install / reinstall the .NET 8 ASP.NET Core Hosting Bundle, then `iisreset` |
| **HTTP 502.5** | App crashed at startup | Toggle `stdoutLogEnabled="true"` in `web.config`, hit the site, read `logs\stdout_*.log`, then turn it off again |
| **HTTP 503** | App pool stopped | Check Event Viewer → Windows Logs → Application; usually permission or config error |
| **Web shows generic "An error occurred while processing your request" on every page** | Most often: `Hosting:RequireHttps=true` while the IIS site is bound to HTTP only (cookies are marked Secure but the browser refuses them over HTTP), or `Api:BaseUrl` is empty. Set `Hosting:RequireHttps` to `false` in `appsettings.Production.json` and confirm `Api:BaseUrl` points at the deployed API (e.g. `http://172.16.0.13/SRTAPI`). For the real exception, set `stdoutLogEnabled="true"` in the Web's `web.config`, hit the page, then read `logs\stdout_*.log`. |
| **WebSocket fails (SignalR falls back to long-polling)** | `WebSocket Protocol` IIS feature not installed at OS level | Install the feature (Server Manager → IIS → Application Development → WebSocket Protocol), then `iisreset`. No per-site `<webSocket>` element is needed. |
| **API returns 401 from Web** | `Cors:AllowedOrigins` empty / mismatched | Server-to-server calls don't need CORS; this only matters when a browser calls the API cross-origin. Add the Web hostname (with scheme) to the API's `Cors:AllowedOrigins` list if you ever embed direct browser → API calls. |
| **Mobile app cannot reach API** | Server firewall / wrong base URL | Open the API port in Windows Firewall; pass the public URL via `--dart-define=API_BASE_URL=http://172.16.0.13/SRTAPI` when building the APK |
| **Database errors after first deploy** | EF migrations not applied | On the server: `dotnet ef database update --project SSC.Persistence --startup-project SSC.API` (run against the production DB) — or run the SQL produced by `dotnet ef migrations script` |

---

## 7. Re-deploying after code changes

1. Locally: `publish.bat`
2. On the server: stop the app pool (`Stop-WebAppPool -Name srt-api-pool`)
3. Replace files under `C:\inetpub\srt-api` (keep `logs\` and `uploads\`)
4. Start the app pool (`Start-WebAppPool -Name srt-api-pool`)
5. Repeat steps 2-4 for `srt-web` if Web changed too

The same flow works for Web Deploy / `msdeploy` if you switch to that later — the `publish` folder layout is unchanged.
