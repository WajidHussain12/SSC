# Camera Scanner Guide

## Scope

Phase 18 upgrades the camera scanner foundation on scanner screens using the browser `BarcodeDetector` API when available.

Covered screens:

- BMU Staff sample registration
- Rider pickup scan
- Lab Staff receipt scan
- Tracking/search scanner entry points where scanner buttons are present

## Behavior

- Hardware scanner/manual input remains the primary fallback.
- Camera scanning starts only after the user clicks the camera button.
- The camera stream is stopped after scan capture or close.
- No frames or images are uploaded or stored.
- Duplicate and submission validation remains server-side.

## Unsupported Browser Behavior

If `BarcodeDetector` or camera access is unavailable, the UI shows a safe fallback message and keeps manual entry active.

## Manual Test Steps

1. Open a scanner page on a camera-capable phone.
2. Click Camera.
3. Approve camera permission.
4. Scan a supported barcode.
5. Verify the scan value appears in the input.
6. Close the scanner and confirm the camera indicator turns off.
7. Deny camera permission and verify a friendly fallback message.

## Known Limitations

- Browser support varies by device.
- Barcode/CN formats must be validated with client devices.
- If a device/browser does not support `BarcodeDetector`, an approved scanner library can be added later.
