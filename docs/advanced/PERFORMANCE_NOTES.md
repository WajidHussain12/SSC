# Performance Notes

## Phase 18 Review

The dashboard, report, tracking, assignment, lab receipt, lab report, and notification paths were reviewed for safe optimizations that do not require a migration.

## Current Practices

- Read-heavy queries use `AsNoTracking` in key reporting paths.
- Report pages are paginated.
- Exports have a configurable maximum row limit.
- Default export date range limits broad accidental exports.
- File upload remains streamed through request handling and stores files outside the database.

## Watch List

- Dashboard counts may need caching if production data grows.
- Report queries may need database indexes after measuring real filters.
- Tracking timeline queries may need targeted indexes for Barcode/CN/Ticket lookups under high volume.
- SignalR multi-server deployments require a backplane.

## Index Guidance

Do not add indexes casually. If slow queries appear in production, review query plans first and propose exact indexes with migration risk assessment.

## Operational Checks

- Monitor slow dashboard/report endpoints.
- Keep exports date-filtered.
- Review file upload size and disk growth.
- Confirm logs do not contain secrets or excessive patient data.
