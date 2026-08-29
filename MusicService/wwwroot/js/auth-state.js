function parseJwt(token) {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(window.atob(base64).split('').map(function (c) {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));
        return JSON.parse(jsonPayload);
    } catch (e) {
        return null;
    }
}

document.addEventListener('DOMContentLoaded', () => {
    const authBtn = document.getElementById('authBtn');
    const regBtn = document.getElementById('regBtn'); // Находим новую кнопку
    const token = localStorage.getItem('jwtToken');

    if (!authBtn) return;

    if (token) {
        const payload = parseJwt(token);
        const userId = payload ? (payload.nameid || payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"]) : null;

        // Настраиваем кнопку профиля
        authBtn.textContent = 'Мій Профіль';
        authBtn.href = userId ? `/profile/${userId}` : '/login.html';
        authBtn.classList.remove('highlight');

        // Прячем кнопку регистрации, так как мы уже в аккаунте
        if (regBtn) {
            regBtn.style.display = 'none';
        }
    } else {
        // Настраиваем кнопку входа
        authBtn.textContent = 'Увійти';
        authBtn.href = '/login.html';
        authBtn.classList.remove('highlight');

        // Показываем кнопку регистрации (если она была скрыта)
        if (regBtn) {
            regBtn.style.display = 'block';
            regBtn.classList.add('highlight'); // Делаем её акцентной
        }
    }
});