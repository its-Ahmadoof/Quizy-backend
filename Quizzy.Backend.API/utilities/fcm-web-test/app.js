import { initializeApp } from "https://www.gstatic.com/firebasejs/10.12.1/firebase-app.js";
import { getMessaging, getToken, onMessage } from "https://www.gstatic.com/firebasejs/10.12.1/firebase-messaging.js";

const initBtn = document.getElementById("init-btn");
const tokenBtn = document.getElementById("token-btn");
const statusEl = document.getElementById("status");
const tokenOutput = document.getElementById("token-output");
const logOutput = document.getElementById("log-output");
const configInput = document.getElementById("config-input");
const vapidInput = document.getElementById("vapid-input");

let messaging;
let firebaseConfig;

const log = (message) => {
    const time = new Date().toLocaleTimeString();
    logOutput.textContent = `[${time}] ${message}\n${logOutput.textContent}`;
};

const setStatus = (text) => {
    statusEl.textContent = `Status: ${text}`;
    log(text);
};

initBtn.addEventListener("click", async () => {
    try {
        const configJson = configInput.value.trim();
        if (!configJson) {
            alert("Paste your Firebase config JSON first.");
            return;
        }

        firebaseConfig = JSON.parse(configJson);
        const app = initializeApp(firebaseConfig);
        messaging = getMessaging(app);
        tokenBtn.disabled = false;
        setStatus("Firebase initialised. Ready for token retrieval.");

        const registration = await navigator.serviceWorker.register("./firebase-messaging-sw.js");
        await ensureServiceWorkerConfig(registration);
        log(`Service worker registered: ${registration.scope}`);

        onMessage(messaging, (payload) => {
            setStatus("Foreground message received. Check the log for payload details.");
            log(JSON.stringify(payload, null, 2));
        });
    } catch (err) {
        console.error(err);
        setStatus(`Initialisation failed: ${err.message}`);
    }
});

tokenBtn.addEventListener("click", async () => {
    if (!messaging) {
        alert("Initialise Firebase first.");
        return;
    }

    if (!firebaseConfig) {
        alert("Firebase config missing; initialise again.");
        return;
    }

    const vapidKey = vapidInput.value.trim();
    if (!vapidKey) {
        alert("Enter your Web Push certificate key (VAPID key).");
        return;
    }

    try {
        setStatus("Requesting notification permission…");
        const permission = await Notification.requestPermission();
        if (permission !== "granted") {
            setStatus("Notification permission denied.");
            return;
        }

        setStatus("Fetching FCM registration token…");
        const currentToken = await getToken(messaging, {
            vapidKey,
            serviceWorkerRegistration: await navigator.serviceWorker.ready,
        });
        if (currentToken) {
            tokenOutput.textContent = currentToken;
            setStatus("Token retrieved. Copy it into your API request.");
        } else {
            setStatus("No registration token available. Ensure you enabled FCM in the Firebase console.");
        }
    } catch (err) {
        console.error(err);
        setStatus(`Token retrieval failed: ${err.message}`);
    }
});

async function ensureServiceWorkerConfig(registration) {
    const worker = registration.active ?? registration.waiting ?? registration.installing;
    if (!worker) {
        await new Promise((resolve) => setTimeout(resolve, 200));
        return ensureServiceWorkerConfig(registration);
    }

    worker.postMessage({
        type: "INIT_CONFIG",
        payload: firebaseConfig,
    });
}
