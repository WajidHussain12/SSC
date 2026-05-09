# SignalR Real-Time Guide

## Scope

Phase 18 adds an authenticated SignalR foundation at:

- `/hubs/status`

The hub is for operational status events such as report finalization, notification status updates, and future dashboard refresh prompts.

## Security

- Hub connections require authentication.
- JWT bearer tokens are supported through the normal `Authorization` header and the SignalR `access_token` query value.
- Hubs do not contain business logic.
- Events should avoid patient-sensitive data and should send role/scope-safe status messages only.
- Server group membership is assigned by the server from authenticated claims.

## Groups

- Admin role group
- Project Manager role group
- User-specific group
- BMU-specific group
- Laboratory-specific group
- Rider-specific group

## MVC Client Status

The local SignalR browser client asset is bundled from NPM. The MVC script is defensive: if no approved token bridge/reverse proxy configuration exists, pages continue to work normally without live updates.

## Test Steps

1. Call `/hubs/status/negotiate?negotiateVersion=1` without a token and verify `401`.
2. Login through `/api/auth/login`.
3. Call the negotiate endpoint with the JWT and verify success.
4. Finalize a lab report and verify a `ReportFinalized` event can be broadcast.
5. Confirm dashboard pages still load if SignalR is unavailable.

## Known Limitations

- Cross-site deployment needs a secure approved token strategy or reverse proxy path for browser connections.
- Multi-server hosting will require a SignalR backplane.
