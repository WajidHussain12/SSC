# Google Maps / Routes Guide

## Scope
Google Maps/Routes support is config-driven and optional. Geofence validation does not depend on Google.

## Configuration
- `GoogleMaps:Enabled`
- `GoogleMaps:WebApiKey`
- `GoogleMaps:ServerApiKey`
- `GoogleMaps:UseMockProvider`
- `GoogleMaps:RoutesApiBaseUrl`
- `GoogleMaps:GeocodingApiBaseUrl`
- `GoogleMaps:DefaultCountry`

## Key Rules
- `WebApiKey` is for optional browser map UI only.
- `ServerApiKey` is backend-only and must never be exposed to frontend code, logs, docs, tickets, or screenshots.
- When `UseMockProvider` is true, route distance falls back to deterministic straight-line distance.
- When Google is enabled but no server key is configured, route calculation returns a safe configuration-needed result.

## Known Limitation
The Google HTTP provider call is intentionally deferred until provider/account approval and key rotation are complete.
