(function () {
    const showToast = (message) => {
        if (!message) {
            return;
        }

        const toast = document.createElement('div');
        toast.className = 'fixed bottom-4 right-4 z-50 max-w-sm rounded-md border border-blue-200 bg-white px-4 py-3 text-sm text-blue-950 shadow-lg';
        toast.textContent = message;
        document.body.appendChild(toast);
        window.setTimeout(() => toast.remove(), 5000);
    };

    document.addEventListener('DOMContentLoaded', () => {
        if (!window.signalR) {
            return;
        }

        const token = document.querySelector('meta[name="api-access-token"]')?.getAttribute('content');
        if (!token) {
            return;
        }

        // Hub URL comes from window.SRT.hubUrl (set by _Layout from appsettings.json:Api).
        // It points at the API server (not the Web origin), so the realtime feed works
        // even when Web and API are hosted on different IIS sub-applications.
        const hubUrl = (window.SRT && window.SRT.hubUrl) || '/hubs/status';
        const connection = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl, { accessTokenFactory: () => token })
            .withAutomaticReconnect()
            .build();

        connection.on('statusChanged', (event) => {
            showToast(event?.message || event?.title || 'Status updated. Refresh to view the latest data.');
            document.dispatchEvent(new CustomEvent('ssc:statusChanged', { detail: event }));
        });

        connection.start().catch(() => {
            showToast('Real-time updates are temporarily unavailable. The page will continue to work normally.');
        });
    });
})();
