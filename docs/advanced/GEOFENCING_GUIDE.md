# Geofencing Guide

## Scope
Phase 25 adds backend-first geofence validation for rider pickup, rider delivery, and lab confirmation/POD actions.

## Configuration
- `GeoFencing:Enabled`: enables validation/logging.
- `GeoFencing:DefaultRadiusMeters`: fallback radius when no explicit radius is configured.
- `GeoFencing:MaxAllowedAccuracyMeters`: maximum accepted device accuracy.
- `GeoFencing:EnableStrictValidation`: blocks required actions when location is missing/outside radius.
- `GeoFencing:AllowProjectManagerOverride`: reserved for future override workflow.

## Behavior
- Pickup validates against the assigned BMU geofence.
- Delivery and lab confirmation validate against the assigned laboratory geofence.
- Geofencing works without Google Maps.
- Every attempted validation writes a `TaskGeoFenceLog` when validation is attempted.

## Security
- Server-side validation is the source of truth.
- Google server keys must never be sent to the browser.
- Raw coordinates should be limited to authorized operational views.

## Manual Tests
1. Configure one active BMU geofence and one active Lab geofence.
2. Submit rider pickup with inside coordinates.
3. Submit rider pickup with outside coordinates.
4. Submit delivery with lab coordinates.
5. Confirm `TaskGeoFenceLog` entries are created.
