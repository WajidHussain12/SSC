# SSC UAT Checklist

## Test Environment
- Environment name:
- URL:
- Database:
- Build/version:
- Test date:
- Tester:

## Test User Roles
- Admin:
- Project Manager:
- BMU Admin:
- BMU Staff:
- Rider:
- Lab Staff:

## Admin Setup Tests
- Admin login succeeds.
- Admin dashboard opens.
- Admin can create city, area, BMU, laboratory, rider, project manager, BMU admin, BMU staff, and lab staff.
- Duplicate email validation is shown clearly.
- Admin can activate/deactivate users.
- Admin can access reports and tracking.

## BMU Registration Tests
- BMU Staff login succeeds.
- BMU Staff can open sample registration.
- Patient registration requires patient name, mobile number, and at least one Barcode/CN.
- Hardware scanner input supports Enter after scan.
- Duplicate Barcode/CN is blocked.
- Registration creates a ticket and barcode list.
- BMU Staff sees only own BMU records.

## Project Manager Tests
- Project Manager login succeeds.
- Project Manager can view BMUs with pending samples.
- Project Manager can view active riders.
- Project Manager can assign rider to BMU and lab.
- Rider with an active assignment is blocked from another active assignment.
- Project Manager cannot access user registration forms.
- Assignment status appears in dashboards/reports.

## Rider Tests
- Rider login succeeds.
- Rider sees only own assignments.
- Rider can start pickup.
- Rider can scan Barcode/CN at pickup.
- Duplicate pickup scan is blocked.
- Pickup completion is blocked until all samples are scanned.
- Rider can depart to lab and mark arrived at lab.

## Lab Receipt Tests
- Lab Staff login succeeds.
- Lab Staff sees only own lab pending receipts.
- Lab Staff can scan received samples.
- Duplicate lab receipt scan is blocked.
- Missing/damaged/broken/rejected conditions require remarks.
- Lab receipt completion is blocked until all samples are resolved.
- Completed receipt updates assignment and sample status.

## Lab Report Tests
- Lab Staff can view lab report worklist after lab receipt.
- Lab Staff can mark report ready.
- Upload without file fails validation.
- Unsupported file extension fails validation.
- Valid PDF upload succeeds.
- Finalization requires confirmation.
- Finalized reports cannot be changed by Lab Staff.
- SMS and WhatsApp notification logs are created or skipped according to provider configuration.
- Authorized download works.

## Reporting And Tracking Tests
- Admin dashboard counts update after workflow activity.
- Project Manager dashboard shows assignment/performance status.
- BMU dashboards show own BMU data only.
- Rider dashboard shows own assignment status.
- Lab Staff dashboard shows own lab receipt/report status.
- Tracking by ticket number works.
- Tracking by Barcode/CN works.
- Timeline includes registration, scans, assignment, receipt, report, and notification events.

## Security Tests
- Logged-out users are redirected to login.
- Invalid login fails safely.
- User roles cannot access unauthorized areas.
- Admin has full access.
- Project Manager has monitoring/assignment access but no registration form access.
- BMU Admin manages only own BMU users.
- BMU Staff sees only own BMU samples.
- Rider sees only own assignments.
- Lab Staff sees only own lab receipts/reports.
- Test passwords and secrets are not pasted into screenshots, tickets, email, chat, or documents.
- Real patient data is not used unless explicitly approved for the UAT environment.

## Mobile Tests
- Login page works at 360px width.
- Dashboard cards stack correctly.
- Tables do not break the layout.
- BMU scan form is usable on mobile.
- Rider pickup scan page is usable on mobile.
- Lab receipt scan page is usable on mobile.
- Lab report upload page is usable on mobile.
- Mobile sidebar opens and closes.
- Camera scan button either captures a barcode on supported devices or shows a clear fallback message.
- Manual/hardware scanner entry still works when camera scanning is unavailable.

## Export And Real-Time Tests
- Admin CSV export downloads from at least one report page.
- Scoped role exports contain only allowed records.
- Dashboard pages continue to load if real-time updates are unavailable.

## Sign-Off
- UAT result: Pass / Fail / Pass with issues
- Open critical issues:
- Client representative:
- Signature:
- Date:
