# Release Notes - Phase 16

## Included Modules
- Authentication and role-based access.
- Admin registration and master setup.
- BMU Staff patient/sample Barcode/CN registration.
- Project Manager rider assignment.
- Rider pickup, depart, and arrive flow.
- Lab receipt/POD scanning.
- Lab report ready, upload, and finalization.
- SMS/WhatsApp notification log foundation.
- Dashboards, reports, and tracking.
- Mobile/scanner UX foundation.
- UAT documentation.
- Deployment and security documentation.
- SignalR real-time status foundation.
- Browser camera scanner foundation using local/static assets only.
- CSV report export foundation.
- Provider-neutral SMS/WhatsApp adapter and retry documentation.

## Out Of Scope
- Physical report delivery.
- Real SMS/WhatsApp provider live sending unless credentials/specification are configured and approved.
- Native mobile app.
- Image-to-PDF conversion unless approved/implemented.

## Known Limitations
- Provider notifications are mock/log foundation when providers are disabled.
- Provider-neutral SMS/WhatsApp adapters support disabled/TestMode behavior and require provider-specific credential/spec validation before live sends.
- Camera scanning depends on browser/device `BarcodeDetector` support and falls back to manual entry.
- SignalR browser updates need an approved token bridge/reverse proxy configuration in split API/Web deployments.
- Manual client device UAT may still be required.
- Exposed development secrets must be rotated before production use.
