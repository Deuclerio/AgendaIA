/**
 * Service Worker para notificações push (AtendeFlux).
 * Escopo: raiz do app. Gerencia eventos 'push' e 'notificationclick'.
 */
'use strict';

self.addEventListener('push', function (event) {
    if (!event.data) return;
    var data = {};
    try {
        data = event.data.json();
    } catch (e) {
        data = { title: 'AtendeFlux', body: event.data.text() || 'Nova notificação' };
    }
    var title = data.title || 'AtendeFlux';
    var options = {
        body: data.body || '',
        icon: '/favicon.ico',
        badge: '/favicon.ico',
        tag: data.tag || 'atendaflux-push',
        data: { url: data.url || '/' },
        requireInteraction: false
    };
    event.waitUntil(
        self.registration.showNotification(title, options)
    );
});

self.addEventListener('notificationclick', function (event) {
    event.notification.close();
    var url = (event.notification.data && event.notification.data.url) || '/';
    event.waitUntil(
        clients.matchAll({ type: 'window', includeUncontrolled: true }).then(function (clientList) {
            for (var i = 0; i < clientList.length; i++) {
                var client = clientList[i];
                if (client.url.indexOf(self.location.origin) === 0 && 'focus' in client) {
                    client.navigate(url);
                    return client.focus();
                }
            }
            if (clients.openWindow) return clients.openWindow(url);
        })
    );
});
