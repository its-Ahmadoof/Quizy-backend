importScripts("https://www.gstatic.com/firebasejs/10.12.1/firebase-app-compat.js");
importScripts("https://www.gstatic.com/firebasejs/10.12.1/firebase-messaging-compat.js");

// Messaging is initialised once we receive the project config from the page.
self.addEventListener("message", (event) => {
    if (event.data?.type !== "INIT_CONFIG") {
        return;
    }

    if (!firebase.apps.length) {
        firebase.initializeApp(event.data.payload);
    }

    const messaging = firebase.messaging();
    messaging.onBackgroundMessage((payload) => {
        const { title, body, image } = payload.notification ?? {};
        self.registration.showNotification(title ?? "Quizzy notification", {
            body,
            icon: image,
            data: payload.data,
        });
    });
});
