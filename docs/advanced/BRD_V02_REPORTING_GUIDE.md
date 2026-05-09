# BRD V.02 Reporting Guide

## New Reporting Areas
- Registration listing: `/api/reports/registrations`
- Damage/feedback report: `/api/reports/damages`
- Geofence/mileage report: `/api/reports/geofencing`
- CSV exports are available through `/export` endpoints for these report types.

## Dashboard KPIs
Admin dashboard now includes BRD V.02 operational counts such as pickup requests, assigned tasks, picked up, delivered, completed, total damages reported, SMS sent/not-sent, and geofence outside counts.

## Registration Listing
The registration report includes ticket, barcode/CN, patient, BMU, Lab, rider where available, current status, test/notification summary, and registration time.

## Damage Report
The damage report includes issue type, remarks, ticket/barcode/CN, BMU, Lab, rider where available, status, and reported time.

## Geofence Report
The geofence report includes event type, distance, allowed radius, validation message, inside/outside status, rider/BMU/Lab context, and captured time.

## Role Scoping
- Admin and Project Manager: operational network visibility.
- BMU roles: own BMU records.
- Lab Staff: own lab records.
- Rider: own assignment records.

## Known Limitations
- Excel/PDF exports remain deferred unless approved.
- Google Routes live HTTP calls remain deferred pending provider approval and secure server key setup.
