self.addEventListener("push", (event) => {
    let data = {};
    try { data = event.data ? event.data.json() : {}; } catch {}

    const title = data.title || "Уведомление";
    const options = {
        body: data.body || "",
        icon: data.icon || "/icon-192.png",
        data: data.url || "/",
    };

    event.waitUntil(self.registration.showNotification(title, options));
});

self.addEventListener("notificationclick", (event) => {
    event.notification.close();

    const url = event.notification.data || "/";

    event.waitUntil((async () => {
        const allClients = await clients.matchAll({
            type: "window",
            includeUncontrolled: true,
        });

        for (const client of allClients) {
            if (client.url.includes(self.location.origin)) {
                await client.focus();
                return client.navigate(url);
            }
        }

        if (clients.openWindow) {
            return clients.openWindow(url);
        }
    })());
});
