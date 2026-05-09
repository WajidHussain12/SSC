# Final Maintenance Backlog

This backlog captures open follow-ups after the completed UAT, deployment, go-live, notification, realtime, export, and closure phases. It does not approve implementation by itself.

| Backlog ID | Title | Category | Priority | Description | Impact | Recommended Action | Requires Migration | Requires Client Approval | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MB-001 | Real SMS provider live validation | Provider integration | P1 | Validate approved SMS provider URL, token, sender ID, templates, sandbox number, rate limits, and production delivery policy. | Patient notifications stay in disabled/test/foundation mode until validated. | Configure environment variables, test with approved number, review logs. | No | Yes | Deferred |
| MB-002 | Real WhatsApp provider live validation | Provider integration | P1 | Validate approved WhatsApp provider API, template name, media/link policy, sender number, and production delivery policy. | WhatsApp report delivery remains disabled/test/foundation mode until validated. | Configure environment variables, test approved template and number, review logs. | No | Yes | Deferred |
| MB-003 | Secret rotation confirmation | Security | P0 | Previously exposed development credentials must be rotated before production use. | Production launch should not use compromised secrets. | Rotate MySQL password, JWT key, Admin password, and provider tokens when configured. | No | Yes | Open |
| MB-004 | Client mobile camera scanner device testing | Mobile/scanner | P2 | Browser camera scanner depends on device/browser support for BarcodeDetector. | Manual and hardware scanner fallback remains available. | Test on approved Android/iOS devices and approve scanner package/fallback strategy if needed. | No | Yes | Deferred |
| MB-005 | SignalR production hosting strategy | Realtime | P2 | Current realtime foundation is safe and authenticated, but production browser token bridge/reverse proxy and scale-out strategy need approval. | Dashboards work without realtime; live updates may need environment-specific setup. | Approve deployment topology, token handoff strategy, and backplane if multi-server hosting is used. | No | Yes | Deferred |
| MB-006 | Excel/PDF exports | Reporting | P3 | CSV exports are implemented; Excel/PDF exports remain optional. | Users may request richer offline reports. | Add only after approved output templates and security review. | No | Yes | Deferred |
| MB-007 | Dashboard chart enhancements | UX/reporting | P3 | Dashboard cards and tables are implemented; advanced charts can be added later. | Nice-to-have visualization. | Add lightweight local assets only, no CDN. | No | Yes | Deferred |
| MB-008 | Performance indexes if data grows | Performance | P2 | Current queries use scoped filters, pagination, projections, and AsNoTracking where practical. Additional DB indexes may be required after production volume is known. | Slow dashboards/reports could appear with high data volume. | Capture query plans and add approved indexes through a migration only if justified. | Yes | Yes | Deferred |
| MB-009 | Notification background retry | Operations | P2 | Retry configuration and manual/foundation behavior exist; background retry is disabled by default. | Failed sends need manual retry or future scheduled retry. | Enable only after provider policy, rate limits, and attempt tracking are approved. | Possibly | Yes | Deferred |
| MB-010 | Native/mobile app integration | Future feature | P3 | Current system is responsive web with scanner foundations. | Native device workflows may be requested later. | Define mobile API contract and device requirements before implementation. | No | Yes | Deferred |
| MB-011 | Physical report delivery | Out of scope | P3 | Physical report delivery was removed from scope. | No current impact. | Implement only if client formally re-adds scope and approves data model changes. | Possibly | Yes | Out of scope |

## Critical Open Bugs

No critical open application bugs were identified in the automated regression and closure checks.

## Security Follow-Ups

- Complete secret rotation before production use.
- Keep production secrets in environment variables, IIS/app pool settings, user secrets, or deployment secrets only.
- Do not store real secrets in source-controlled appsettings files or handover documents.

