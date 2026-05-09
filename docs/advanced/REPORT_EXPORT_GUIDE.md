# Report Export Guide

## Scope

Phase 18 adds CSV exports for reporting APIs and MVC report pages.

Supported API endpoints:

- `GET /api/reports/samples/export`
- `GET /api/reports/assignments/export`
- `GET /api/reports/lab-receipts/export`
- `GET /api/reports/lab-reports/export`
- `GET /api/reports/notifications/export`
- `GET /api/reports/rider-performance/export`

## Rules

- Exports use the same role and scope rules as report pages.
- Admin exports all allowed data.
- BMU users export only allowed BMU data.
- Lab Staff exports only own lab data.
- Rider exports only own assignment data.
- CSV is enabled; Excel/PDF remain future enhancements.
- Passwords, tokens, and internal secrets are never exported.

## Configuration

`ReportExportSettings`

- `MaxRows`: maximum rows per export.
- `DefaultDateRangeDays`: default lookback when no start date is provided.

## Manual Test Steps

1. Login as Admin.
2. Open an Admin report page.
3. Click Export CSV.
4. Verify a CSV downloads.
5. Login as a scoped role and verify exported rows respect that scope.
6. Confirm unauthorized users cannot export.

## Known Limitations

- CSV is the only implemented format.
- Large production datasets may require database indexes after real usage metrics are available.
