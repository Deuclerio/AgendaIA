/**
 * AtendeFlux - helpers para AJAX (POST/GET) e autenticação (token JWT)
 */
var site = (function() {
    var TOKEN_KEY = 'atende_token';
    var REFRESH_KEY = 'atende_refresh';
    var EXPIRA_KEY = 'atende_expira';
    var USER_NAME = 'atende_user';
    var USER_EMAIL = 'atende_email';
    var USER_ROLE = 'atende_role';

    function getToken() {
        return localStorage.getItem(TOKEN_KEY);
    }

    function getRole() {
        return localStorage.getItem(USER_ROLE) || '';
    }

    function isAdminSistema() {
        return getRole() === 'AdminSistema';
    }

    function setToken(token, refreshToken, expiraEm, nome, email, role) {
        localStorage.setItem(TOKEN_KEY, token);
        if (refreshToken) localStorage.setItem(REFRESH_KEY, refreshToken);
        if (expiraEm) localStorage.setItem(EXPIRA_KEY, expiraEm);
        if (nome) localStorage.setItem(USER_NAME, nome);
        if (email) localStorage.setItem(USER_EMAIL, email);
        if (role) localStorage.setItem(USER_ROLE, role);
    }

    function clearAuth() {
        localStorage.removeItem(TOKEN_KEY);
        localStorage.removeItem(REFRESH_KEY);
        localStorage.removeItem(EXPIRA_KEY);
        localStorage.removeItem(USER_NAME);
        localStorage.removeItem(USER_EMAIL);
        localStorage.removeItem(USER_ROLE);
    }

    function getAuthHeaders() {
        var t = getToken();
        var h = { 'Content-Type': 'application/json' };
        if (t) h['Authorization'] = 'Bearer ' + t;
        return h;
    }

    function requireAuth() {
        if (!getToken()) {
            window.location.href = '/';
            return false;
        }
        return true;
    }

    function showUserInfo(selector) {
        var nome = localStorage.getItem(USER_NAME) || '';
        var email = localStorage.getItem(USER_EMAIL) || '';
        var el = document.querySelector(selector);
        if (el) el.textContent = nome ? nome + ' (' + email + ')' : email || 'Usuário';
    }

    function apiPost(url, data) {
        return $.ajax({
            url: url,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: getAuthHeaders()
        });
    }

    function apiPut(url, data) {
        return $.ajax({
            url: url,
            type: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: getAuthHeaders()
        });
    }

    function apiGet(url) {
        return $.ajax({
            url: url,
            type: 'GET',
            headers: getAuthHeaders()
        });
    }

    function apiDelete(url) {
        return $.ajax({
            url: url,
            type: 'DELETE',
            headers: getAuthHeaders()
        });
    }

    $(document).ready(function() {
        $(document).ajaxError(function(ev, xhr) {
            if (xhr.status === 401) {
                clearAuth();
                if (!window.location.pathname || window.location.pathname === '/' || window.location.pathname === '/Home/Index')
                    return;
                window.location.href = '/';
            }
        });
        $('#btnSair').on('click', function(e) {
            e.preventDefault();
            clearAuth();
            window.location.href = '/';
        });
    });

    return {
        getToken: getToken,
        getRole: getRole,
        isAdminSistema: isAdminSistema,
        setToken: setToken,
        clearAuth: clearAuth,
        requireAuth: requireAuth,
        showUserInfo: showUserInfo,
        apiPost: apiPost,
        apiPut: apiPut,
        apiGet: apiGet,
        apiDelete: apiDelete
    };
})();
