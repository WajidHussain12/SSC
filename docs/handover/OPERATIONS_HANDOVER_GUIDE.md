# Operations Handover Guide

## System Overview

SSC is an ASP.NET Core 8 solution with separate API and MVC Web applications. The Web application calls the API through typed HttpClient clients. The API uses MediatR/CQRS handlers, services, Identity, and Entity Framework Core persistence.

## Main User Roles

- Admin: full system control.
- Project Manager: assignment, monitoring, reporting, and tracking.
- BMU Admin: own-BMU user management and own-BMU reporting.
- BMU Staff: own-BMU patient/sample Barcode/CN registration and tracking.
- Rider: own assignment pickup, scan, depart, and arrive workflow.
- Lab Staff: own-lab receipt/POD, report upload/finalization, and report status.

## Main Workflow

1. Admin configures masters and users.
2. BMU Staff registers patient samples using Barcode/CN values.
3. Project Manager assigns Rider to BMU and Lab.
4. Rider picks up, scans, departs, and arrives at Lab.
5. Lab Staff receives/scans samples and confirms receipt.
6. Lab Staff marks report ready, uploads/finalizes report, and notification logs are created.
7. Dashboards, reports, and tracking reflect the workflow status.

## Deployment Architecture

- API publish folder: `artifacts/publish/SSC.API`
- Web publish folder: `artifacts/publish/SSC.Web`
- Database: existing MySQL database, migration `20260501120504_InitialCreate`
- Runtime file storage: configured upload root outside source/publish folders
- Runtime logs: configured writable log folder

## Required Environment Variables

Set real values through deployment secrets, IIS/app pool variables, or equivalent secure configuration:

- `ConnectionStrings__SSC_ConnectionString`
- `JwtSettings__Key`
- `JwtSettings__Issuer`
- `JwtSettings__Audience`
- `JwtSettings__DurationInMinutes`
- `SeedSettings__RunOnStartup=false`
- `FileStorageSettings__RootPath`
- `FileStorageSettings__LabReportsPath`
- `FileStorageSettings__MaxFileSizeMb`
- `NotificationSettings__SmsEnabled`
- `NotificationSettings__WhatsAppEnabled`
- Provider settings only when approved and configured.

Do not place real values in source-controlled appsettings files.

## Common Operational Tasks

### Reset User Password

Use the approved Admin UI/API flow when available. Avoid direct production database edits unless approved by the project owner/DBA.

### Activate Or Deactivate User

Use the Admin or BMU Admin user-management screen according to role scope. Do not physically delete users.

### Check Failed Uploads

Review Lab Staff report details, file storage folder permissions, API logs, and configured upload size/extension settings.

### Check Notification Logs

Use notification report/log views or API endpoints. Provider disabled/test mode will create safe skipped/test behavior rather than real delivery.

### Verify Database Connection

Confirm the environment connection string exists, the DB server allows the app host, and the runtime DB user has least required privileges.

### Verify App Starts

Check API site, Web site, logs, process status, database connectivity, and the post-deployment smoke test.

## What Not To Do

- Do not edit production DB manually without approval.
- Do not paste passwords, JWTs, API keys, or connection strings in tickets/chat/docs.
- Do not store uploaded reports in source folders.
- Do not enable seed on startup in production.
- Do not commit local secret files.
- Do not delete UAT/production data without approval.

## Support Escalation

Use the support escalation plan in `docs/go-live/SUPPORT_ESCALATION_PLAN.md`. Critical issues include login failure, data integrity risk, broken core workflow, upload/download failure, or security/access-control failure.

