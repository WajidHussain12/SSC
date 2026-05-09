# Notification Retry Guide

## Scope

Phase 17 introduced provider-neutral SMS/WhatsApp adapters and Phase 18 documents the retry foundation.

## Current Behavior

- Lab report finalization creates append-only notification log rows.
- Provider attempts create additional append-only result rows.
- Disabled or TestMode providers do not call external services.
- Manual retry endpoints can create another append-only retry attempt.
- Sent notifications are not resent automatically.

## Configuration Placeholder

`NotificationRetrySettings`

- `Enabled`: defaults to `false`.
- `IntervalMinutes`: planned background retry interval.
- `MaxAttempts`: maximum retry attempts.
- `BatchSize`: planned retry batch size.

## Why Background Retry Is Disabled

Automatic retry can spam patients if provider rules are not validated. Keep background retry disabled until provider credentials, template rules, rate limits, and approved retry policy are confirmed.

## Manual Test Steps

1. Finalize a lab report with providers disabled or TestMode enabled.
2. Review SMS/WhatsApp notification logs.
3. Retry a failed or pending notification through the API if applicable.
4. Confirm a new append-only log row is created.
5. Confirm Sent notifications are not resent without explicit approval.

## Known Limitations

- No background hosted retry worker is enabled yet.
- Attempt count is represented through append-only rows and existing retry fields; no schema changes were made.
