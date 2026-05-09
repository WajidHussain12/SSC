# Secret Rotation Plan

All secrets used during development or testing must be treated as exposed if they were pasted in chat, screenshots, logs, or source files.

## Required Rotations
1. Rotate the MySQL password for the application database user.
2. Rotate the JWT signing key and ensure it is at least 32 bytes.
3. Reset the seeded Admin password.
4. Rotate SMS provider keys when a real SMS provider is configured.
5. Rotate WhatsApp provider keys when a real WhatsApp provider is configured.
6. Update deployment environment variables or secret store values after rotation.
7. Restart API/Web applications after secret updates.
8. Verify login and protected API access after rotation.
9. Confirm old database/JWT/Admin/provider secrets no longer work.

## Handling Rules
- Never paste secrets in chat, docs, tickets, screenshots, commits, or logs.
- Store production and UAT secrets in environment variables, IIS/app pool variables, user-secrets for local development, or an approved secret manager.
- Keep `appsettings.json` placeholder-only.
- Do not commit `appsettings.Production.json`, `.env`, or local secret files.

## Verification Checklist
- Source config contains placeholders only.
- Deployment secret values are present in the target environment.
- `SeedSettings:RunOnStartup` is false after the initial seed.
- Admin login works with the rotated password.
- API rejects tokens signed with the old JWT key.
- Database accepts the new password and rejects the old password.

