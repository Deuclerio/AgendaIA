/**
 * Módulo de notificações push (AtendeFlux).
 * Solicita permissão, inscreve no Service Worker e envia subscription para a API.
 * Depende de: site.getAuthHeaders, site.apiPost, site.requireAuth
 */
var pushNotifications = (function () {
    var API_PUSH = '/api/push';
    var VAPID_KEY_HEADER = 'vapidPublicKey';

    function urlBase64ToUint8Array(base64String) {
        var padding = '='.repeat((4 - base64String.length % 4) % 4);
        var base64 = (base64String + padding).replace(/-/g, '+').replace(/_/g, '/');
        var rawData = window.atob(base64);
        var outputArray = new Uint8Array(rawData.length);
        for (var i = 0; i < rawData.length; ++i) outputArray[i] = rawData.charCodeAt(i);
        return outputArray;
    }

    function getVapidPublicKey() {
        return new Promise(function (resolve, reject) {
            if (typeof site === 'undefined' || !site.apiGet) {
                reject(new Error('site.apiGet não disponível'));
                return;
            }
            site.apiGet(API_PUSH + '/vapid-public-key')
                .done(function (r) { resolve(r.vapidPublicKey || ''); })
                .fail(function () { reject(new Error('Falha ao obter chave VAPID')); });
        });
    }

    function subscribe() {
        if (!('serviceWorker' in navigator) || !('PushManager' in window)) {
            return Promise.reject(new Error('Push não suportado neste navegador'));
        }
        return getVapidPublicKey().then(function (vapidPublicKey) {
            if (!vapidPublicKey) return Promise.reject(new Error('Chave VAPID não configurada no servidor'));
            return navigator.serviceWorker.ready;
        }).then(function (registration) {
            return registration.pushManager.subscribe({
                userVisibleOnly: true,
                applicationServerKey: urlBase64ToUint8Array(vapidPublicKey)
            });
        }).then(function (subscription) {
            var endpoint = subscription.endpoint;
            var keys = subscription.getKey ? subscription.getKey('p256dh') : null;
            var auth = subscription.getKey ? subscription.getKey('auth') : null;
            if (!keys || !auth) return Promise.reject(new Error('Chaves da inscrição indisponíveis'));
            var p256dh = btoa(String.fromCharCode.apply(null, new Uint8Array(keys)));
            var authKey = btoa(String.fromCharCode.apply(null, new Uint8Array(auth)));
            p256dh = p256dh.replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
            authKey = authKey.replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
            return { endpoint: endpoint, keys: { p256dh: p256dh, auth: authKey } };
        }).then(function (payload) {
            if (typeof site === 'undefined' || !site.apiPost) return Promise.reject(new Error('site.apiPost não disponível'));
            return site.apiPost(API_PUSH + '/subscribe', payload).then(function () { return payload; });
        });
    }

    function unsubscribe() {
        if (!('serviceWorker' in navigator)) return Promise.resolve();
        return navigator.serviceWorker.ready.then(function (registration) {
            return registration.pushManager.getSubscription();
        }).then(function (subscription) {
            if (!subscription || typeof site === 'undefined' || !site.apiDelete) return;
            return site.apiDelete(API_PUSH + '/unsubscribe?endpoint=' + encodeURIComponent(subscription.endpoint));
        });
    }

    function requestPermissionAndSubscribe() {
        if (!('Notification' in window)) return Promise.reject(new Error('Notificações não suportadas'));
        if (Notification.permission === 'granted') return subscribe();
        if (Notification.permission === 'denied') return Promise.reject(new Error('Notificações bloqueadas'));
        return Notification.requestPermission().then(function (permission) {
            if (permission !== 'granted') return Promise.reject(new Error('Permissão negada'));
            return subscribe();
        });
    }

    function isSupported() {
        return 'serviceWorker' in navigator && 'PushManager' in window && 'Notification' in window;
    }

    function registerServiceWorker() {
        if (!('serviceWorker' in navigator)) return Promise.resolve();
        return navigator.serviceWorker.register('/sw.js', { scope: '/' });
    }

    return {
        isSupported: isSupported,
        registerServiceWorker: registerServiceWorker,
        requestPermissionAndSubscribe: requestPermissionAndSubscribe,
        subscribe: subscribe,
        unsubscribe: unsubscribe,
        getVapidPublicKey: getVapidPublicKey
    };
})();
