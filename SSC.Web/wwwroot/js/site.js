document.addEventListener('DOMContentLoaded', () => {
    const focusScannerInput = () => {
        const input = document.querySelector('[data-scanner-input]');
        if (input instanceof HTMLInputElement || input instanceof HTMLTextAreaElement) {
            input.focus();
            input.select?.();
        }
    };

    focusScannerInput();

    document.querySelectorAll('[data-scanner-form]').forEach((form) => {
        form.addEventListener('keydown', (event) => {
            if (event.key !== 'Enter') {
                return;
            }

            const target = event.target;
            if (!(target instanceof HTMLInputElement) || !target.matches('[data-scanner-input]')) {
                return;
            }

            target.value = target.value.trim();
            if (!target.value) {
                event.preventDefault();
                return;
            }

            form.requestSubmit();
        });
    });

    document.querySelectorAll('[data-scan-line-input]').forEach((input) => {
        input.addEventListener('keydown', (event) => {
            if (event.key !== 'Enter') {
                return;
            }

            event.preventDefault();
            const line = input.value.trim();
            const targetSelector = input.getAttribute('data-scan-line-target');
            const target = targetSelector ? document.querySelector(targetSelector) : null;
            const statusSelector = input.getAttribute('data-scan-line-status');
            const status = statusSelector ? document.querySelector(statusSelector) : null;

            if (!(target instanceof HTMLTextAreaElement) || !line) {
                return;
            }

            const existingLines = target.value
                .split(/\r?\n/)
                .map((item) => item.trim())
                .filter(Boolean);

            if (existingLines.some((item) => item.toLowerCase() === line.toLowerCase())) {
                if (status) {
                    status.textContent = 'Duplicate scan ignored.';
                    status.className = 'mt-2 text-xs font-medium text-red-600';
                }
                input.select();
                return;
            }

            existingLines.push(line);
            target.value = existingLines.join('\n');
            input.value = '';

            if (status) {
                status.textContent = 'Scan added. Ready for next barcode.';
                status.className = 'mt-2 text-xs font-medium text-green-700';
            }
        });
    });

    const cameraScanner = {
        stream: null,
        timer: null,
        detector: null,
        modal: null
    };

    const closeCameraScanner = () => {
        window.clearTimeout(cameraScanner.timer);
        cameraScanner.stream?.getTracks().forEach((track) => track.stop());
        cameraScanner.modal?.remove();
        cameraScanner.stream = null;
        cameraScanner.timer = null;
        cameraScanner.modal = null;
    };

    const setScannerTargetValue = (target, value) => {
        if (!(target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement)) {
            return;
        }

        target.value = value.trim();
        target.dispatchEvent(new Event('input', { bubbles: true }));
        target.focus();

        if (target.matches('[data-scan-line-input]') && target.value.includes(',')) {
            target.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', bubbles: true }));
        }
    };

    const openCameraScanner = async (button) => {
        const target = button.closest('form')?.querySelector('[data-scanner-input], [data-scan-line-input]')
            || document.querySelector('[data-scanner-input], [data-scan-line-input]');

        if (!('BarcodeDetector' in window) || !navigator.mediaDevices?.getUserMedia) {
            alert('Camera scanning is not supported by this browser/device yet. Manual Barcode/CN entry remains available.');
            target?.focus?.();
            return;
        }

        cameraScanner.detector = new BarcodeDetector({ formats: ['code_128', 'code_39', 'ean_13', 'qr_code'] });
        cameraScanner.modal = document.createElement('div');
        cameraScanner.modal.className = 'fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4';
        cameraScanner.modal.innerHTML = `
            <div class="w-full max-w-lg rounded-md bg-white p-4 shadow-xl">
                <div class="mb-3 flex items-center justify-between gap-3">
                    <div>
                        <div class="text-sm font-semibold text-gray-950">Camera scan</div>
                        <div class="text-xs text-gray-500">Point the camera at the Barcode/CN sticker.</div>
                    </div>
                    <button type="button" data-camera-close class="rounded-md border border-gray-200 px-3 py-2 text-sm font-semibold text-gray-700">Close</button>
                </div>
                <video data-camera-video class="aspect-video w-full rounded-md bg-black object-cover" muted playsinline></video>
                <div data-camera-status class="mt-3 rounded-md bg-blue-50 px-3 py-2 text-sm text-blue-800">Waiting for camera permission...</div>
            </div>`;
        document.body.appendChild(cameraScanner.modal);
        cameraScanner.modal.querySelector('[data-camera-close]')?.addEventListener('click', closeCameraScanner);

        const video = cameraScanner.modal.querySelector('[data-camera-video]');
        const status = cameraScanner.modal.querySelector('[data-camera-status]');

        try {
            cameraScanner.stream = await navigator.mediaDevices.getUserMedia({
                video: { facingMode: { ideal: 'environment' } },
                audio: false
            });
            video.srcObject = cameraScanner.stream;
            await video.play();
            status.textContent = 'Scanning...';

            const scan = async () => {
                if (!cameraScanner.stream) {
                    return;
                }

                try {
                    const results = await cameraScanner.detector.detect(video);
                    const code = results?.[0]?.rawValue?.trim();
                    if (code) {
                        setScannerTargetValue(target, code);
                        status.textContent = 'Scan captured. Review the value before submitting.';
                        closeCameraScanner();
                        return;
                    }
                } catch {
                    status.textContent = 'Camera scanner could not read this frame. Try manual entry if this continues.';
                }

                cameraScanner.timer = window.setTimeout(scan, 250);
            };

            scan();
        } catch {
            status.textContent = 'Camera permission was denied or no camera is available. Manual entry remains available.';
        }
    };

    document.querySelectorAll('[data-camera-placeholder]').forEach((button) => {
        button.addEventListener('click', () => openCameraScanner(button));
    });

    const setGeoFields = async (form) => {
        const capturedAt = new Date().toISOString();
        form.querySelectorAll('[data-geo-field="CapturedAt"]').forEach((field) => { field.value = capturedAt; });
        form.querySelectorAll('[data-client-action-id]').forEach((field) => {
            if (!field.value) {
                field.value = crypto.randomUUID ? crypto.randomUUID() : `web-${Date.now()}-${Math.random().toString(16).slice(2)}`;
            }
        });

        if (!navigator.geolocation) {
            return;
        }

        try {
            const position = await new Promise((resolve, reject) => {
                navigator.geolocation.getCurrentPosition(resolve, reject, {
                    enableHighAccuracy: true,
                    timeout: 5000,
                    maximumAge: 30000
                });
            });
            form.querySelectorAll('[data-geo-field="Latitude"]').forEach((field) => { field.value = position.coords.latitude; });
            form.querySelectorAll('[data-geo-field="Longitude"]').forEach((field) => { field.value = position.coords.longitude; });
            form.querySelectorAll('[data-geo-field="AccuracyMeters"]').forEach((field) => { field.value = position.coords.accuracy; });
        } catch {
            form.dataset.geoUnavailable = 'true';
        }
    };

    document.querySelectorAll('[data-geo-form]').forEach((form) => {
        form.addEventListener('submit', (event) => {
            if (form.dataset.geoReady === 'true') {
                return;
            }

            event.preventDefault();
            setGeoFields(form).finally(() => {
                form.dataset.geoReady = 'true';
                form.requestSubmit();
            });
        });
    });

    const offlineStorageKey = 'ssc.offline.actions';
    const readOfflineQueue = () => {
        try {
            return JSON.parse(localStorage.getItem(offlineStorageKey) || '[]');
        } catch {
            return [];
        }
    };
    const writeOfflineQueue = (items) => {
        localStorage.setItem(offlineStorageKey, JSON.stringify(items));
        document.querySelectorAll('[data-offline-count]').forEach((node) => {
            node.textContent = items.length.toString();
        });
    };

    const offlinePanel = document.createElement('div');
    offlinePanel.className = 'fixed bottom-4 right-4 z-40 rounded-md border border-gray-200 bg-white px-3 py-2 text-xs font-medium text-gray-700 shadow-lg';
    offlinePanel.innerHTML = `<span data-offline-state></span> · pending <span data-offline-count>${readOfflineQueue().length}</span> <button type="button" data-offline-sync class="ml-2 text-blue-700">Sync</button>`;
    if (document.body && document.querySelector('[data-offline-action-type]')) {
        document.body.appendChild(offlinePanel);
    }

    const updateOfflineState = () => {
        document.querySelectorAll('[data-offline-state]').forEach((node) => {
            node.textContent = navigator.onLine ? 'Online' : 'Offline';
            node.className = navigator.onLine ? 'text-green-700' : 'text-red-700';
        });
    };
    updateOfflineState();
    window.addEventListener('online', updateOfflineState);
    window.addEventListener('offline', updateOfflineState);
    writeOfflineQueue(readOfflineQueue());

    document.querySelectorAll('[data-offline-action-type]').forEach((form) => {
        form.addEventListener('submit', (event) => {
            if (navigator.onLine || form.dataset.offlineQueued === 'true') {
                return;
            }

            event.preventDefault();
            const data = new FormData(form);
            const clientActionId = data.get('ClientActionId') || (crypto.randomUUID ? crypto.randomUUID() : `web-${Date.now()}`);
            const payload = {};
            data.forEach((value, key) => {
                if (key !== '__RequestVerificationToken' && value !== '') {
                    payload[key] = value;
                }
            });
            payload.AssignmentId = form.getAttribute('data-assignment-id');

            const queue = readOfflineQueue();
            queue.push({
                clientActionId,
                actionType: Number(form.getAttribute('data-offline-action-type')),
                entityType: form.getAttribute('data-offline-entity-type') || 'Unknown',
                entityId: form.getAttribute('data-assignment-id'),
                capturedAt: payload.CapturedAt || new Date().toISOString(),
                latitude: payload.Latitude ? Number(payload.Latitude) : null,
                longitude: payload.Longitude ? Number(payload.Longitude) : null,
                accuracyMeters: payload.AccuracyMeters ? Number(payload.AccuracyMeters) : null,
                payload
            });
            writeOfflineQueue(queue);
            form.dataset.offlineQueued = 'true';
            alert('You are offline. This action was saved locally and can be synced when the connection returns.');
        });
    });

    document.querySelector('[data-offline-sync]')?.addEventListener('click', async () => {
        const queue = readOfflineQueue();
        if (!queue.length) {
            return;
        }

        try {
            // PathBase (set by _Layout from Request.PathBase) keeps this request
            // inside the IIS sub-application (e.g. /SRTWEB/Offline/Sync) when present.
            const pathBase = (window.SRT && window.SRT.pathBase) || '';
            const response = await fetch(pathBase + '/Offline/Sync', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ platform: 1, actions: queue })
            });
            if (!response.ok) {
                throw new Error('Sync failed');
            }

            writeOfflineQueue([]);
            alert('Offline actions synced. Refresh the page to see the latest server state.');
        } catch {
            alert('Offline sync could not complete. Please stay signed in and try again when online.');
        }
    });

    document.querySelectorAll('[data-file-input]').forEach((input) => {
        input.addEventListener('change', () => {
            const targetSelector = input.getAttribute('data-file-preview');
            const target = targetSelector ? document.querySelector(targetSelector) : null;
            const file = input.files?.[0];

            if (target) {
                target.textContent = file
                    ? `${file.name} (${Math.ceil(file.size / 1024)} KB)`
                    : 'No file selected.';
            }
        });
    });

    document.querySelectorAll('[data-finalize-confirm]').forEach((form) => {
        form.addEventListener('submit', (event) => {
            const checkbox = form.querySelector('input[name="Confirmed"]');
            if (checkbox instanceof HTMLInputElement && !checkbox.checked) {
                event.preventDefault();
                alert('Please confirm the uploaded report before finalizing.');
            }
        });
    });
});
