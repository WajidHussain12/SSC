# Logging And Monitoring Guide

## Log Location
Use a server-approved log folder outside source control and publish output. Ensure the app pool identity has write permission when file logging is enabled.

## Do Not Log
- Passwords.
- JWT tokens.
- Full connection strings.
- SMS or WhatsApp provider keys.
- Sensitive patient details unless required for audited diagnostics.

## Suggested Levels
- UAT: `Information` with careful review.
- Production: `Warning` by default, increase temporarily for diagnostics.

## Troubleshooting
- Startup failure: verify environment variables and app pool permissions.
- Database errors: verify network, credentials, database name, and MySQL whitelist.
- Upload errors: verify upload folder path and write permission.
- Authentication errors: verify JWT issuer, audience, key length, and clock sync.

## UAT Issue Process
1. Capture role, screen, expected result, actual result, and timestamp.
2. Do not include secrets or real patient data in bug reports.
3. Attach screenshots only after checking that no passwords or private patient information are visible.
