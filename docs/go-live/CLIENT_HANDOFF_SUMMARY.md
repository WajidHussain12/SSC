# Client Handoff Summary

## Project Overview
SSC/SRT is a sample tracking system for BMU collection, rider pickup, lab receipt/POD, lab report upload/finalization, notifications, dashboards, and tracking.

## User Roles
- Admin
- Project Manager
- BMU Admin
- BMU Staff
- Rider
- Lab Staff

## Main Workflow
1. BMU Staff registers patient and Barcode/CN sample bottles.
2. Project Manager assigns Rider to BMU and Lab.
3. Rider scans pickup, completes pickup, departs, and arrives at Lab.
4. Lab Staff scans receipt and confirms POD.
5. Lab Staff marks report ready, uploads PDF, and finalizes report.
6. Notification logs are created for SMS/WhatsApp.
7. Dashboards and tracking reflect workflow status.

## Deployment Artifacts
- `artifacts/publish/SSC.API`
- `artifacts/publish/SSC.Web`

## Handoff Documents
- UAT checklist and bug template.
- Deployment guides.
- Security checklists.
- Go-live runbook.
- Rollback plan.
- Post-go-live monitoring plan.

## Known Limitations
- Real SMS/WhatsApp providers require approved provider credentials/specification.
- Camera scanner requires device/browser validation.
- SignalR, exports, and further performance tuning are optional enhancements.
- Physical report delivery is out of scope.

## Support Process
Use the support escalation plan for production/UAT issues. Do not include secrets in tickets, screenshots, chat, or emails.

## Sign-Off
- Client representative:
- Project owner:
- Date:
- Signature:
