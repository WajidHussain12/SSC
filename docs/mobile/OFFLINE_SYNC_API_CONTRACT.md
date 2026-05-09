# Offline Sync API Contract

## Endpoint
`POST /api/offline/sync`

Authentication is required. The server uses the authenticated identity for all permission and scope checks.

## Request Shape
```json
{
  "deviceId": "device-id-placeholder",
  "platform": "Android",
  "appVersion": "1.0.0",
  "actions": [
    {
      "clientActionId": "unique-client-id",
      "actionType": "PickupScanned",
      "entityType": "BmuRiderAssignment",
      "entityId": "assignment-id",
      "capturedAt": "2026-05-09T10:00:00Z",
      "latitude": 24.8607,
      "longitude": 67.0011,
      "accuracyMeters": 20,
      "payload": {
        "assignmentId": "assignment-id",
        "barcodeValue": "barcode",
        "cnNumber": "cn"
      }
    }
  ]
}
```

## Response Statuses
- `Processed`: action was applied.
- `Duplicate`: same action already exists and was not executed again.
- `Conflict`: server state changed; refresh before retrying.
- `Failed`: processing failed safely.
- `Rejected`: unsupported, invalid, or unauthorized action.

## Client Guidance
- Keep a durable local queue.
- Use one stable `clientActionId` per captured action.
- Preserve `capturedAt` and geolocation fields.
- Do not store passwords, JWT signing keys, provider tokens, connection strings, or patient report files in the local queue.
- Flutter should encrypt local queue storage where platform support allows.
