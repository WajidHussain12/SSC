# SSC Test Data Guide

Use controlled test data during UAT. Do not use real patient information unless the client has explicitly approved it for the test environment.

Do not paste database passwords, JWT keys, Admin passwords, SMS/WhatsApp keys, or full connection strings into UAT documents, screenshots, emails, chat, or bug reports.

## Recommended Organization Data
- City: Test City
- Area: Test Area
- Laboratory code: TEST-LAB
- Laboratory name: Test Laboratory
- BMU code: TEST-BMU
- BMU name: Test BMU
- Rider name: Test Rider

## Recommended Test Users
- Admin: use configured UAT admin account.
- Project Manager: pm.test@ssc.local
- BMU Admin: bmuadmin.test@ssc.local
- BMU Staff: bmustaff.test@ssc.local
- Rider: rider.test@ssc.local
- Lab Staff: labstaff.test@ssc.local

Use strong temporary passwords and do not share them in bug reports, screenshots, email, or chat messages.

## Recommended Patient Samples
- Patient name: Test Patient One
- Patient mobile: 03001234567

## Barcode / CN Examples
- TEST-BC-001 / TEST-CN-001
- TEST-BC-002 / TEST-CN-002
- TEST-BC-003 / TEST-CN-003

## Phase 18 Device Checks
- Use printed or screen-displayed test Barcode/CN values for camera scanner testing.
- Do not use real patient data during scanner or export UAT unless approved.
- Keep manual entry available for devices that do not support browser camera scanning.

Each BarcodeValue and CNNumber must be unique. If the same values have already been used, append a UAT run suffix such as `-UAT01`.

## Workflow Sequence
1. Admin creates or verifies city, area, lab, BMU, rider, and users.
2. BMU Staff registers patient with one or more Barcode/CN values.
3. Project Manager assigns rider to the BMU and lab.
4. Rider starts pickup, scans all Barcode/CN values, completes pickup, departs, and arrives at lab.
5. Lab Staff scans receipt, resolves all samples, and completes lab receipt.
6. Lab Staff marks report ready, uploads PDF, confirms finalization, and verifies notification logs.
7. Admin or Project Manager verifies dashboards, reports, and tracking.

## Cleanup Guidance
Prefer using fresh unique test codes for each UAT run. Do not run destructive SQL in production or shared UAT databases.

If cleanup is required, prepare a reviewed cleanup plan first and run it only after approval from the project owner and database owner.
