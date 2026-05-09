# Offline Sync Guide

## Scope
Phase 26 adds a backend `/api/offline/sync` endpoint and a lightweight web local queue foundation for scanner/action pages.

## Supported Action Types
- `RegistrationCreated`
- `PickupRequested`
- `PickupScanned`
- `PickupCompleted`
- `DeliveryMarked`
- `LabReceiptScanned`
- `LabFeedbackSubmitted`
- `LabReceiptCompleted`
- `ResultNotificationRequested`

## Rules
- Authentication is required.
- The server trusts the authenticated user, not a client-supplied user id.
- Every action must include `ClientActionId`.
- Duplicate `ClientActionId` is idempotent when the user and payload match.
- Same barcode/CN with a different `ClientActionId` still follows normal duplicate scan rules.
- Offline sync does not bypass role, BMU, rider, lab, status, or geofence validation.

## Web Queue
The web foundation stores minimal pending action payloads in local storage when selected scanner forms are submitted offline. The browser never stores passwords, provider keys, JWT signing keys, or connection strings.

## Conflict Handling
Conflicts are returned per action. The client should refresh state, retry only when appropriate, or contact a supervisor for manual review.
