// Находим модальное окно в HTML по его ID
const modal = document.getElementById('authModal');

// Функция для показа окна
function showAuthModal() {
    // Проверяем, есть ли токен в памяти
    const token = localStorage.getItem('jwtToken');

    if (token) {
        // Если токен ЕСТЬ — значит пользователь уже вошел! 
        // Окно не показываем. Вместо этого тут мы будем запускать музыку.
        // Пока просто выведем сообщение для теста:
        alert('Ви авторизовані! Тут почне грати музика 🎵');
        return; // Прерываем функцию, окно не откроется
    }

    // Если токена НЕТ — показываем окно с просьбой войти
    if (!modal) return;
    modal.style.display = 'block';
    setTimeout(() => {
        modal.classList.add('show');
    }, 10);
}

// Функция для скрытия окна
function hideAuthModal() {
    if (!modal) return;
    modal.classList.remove('show');
    setTimeout(() => {
        modal.style.display = 'none';
    }, 300);
}

// Закрытие окна по клику вне его области
window.onclick = function (event) {
    if (event.target === modal) {
        hideAuthModal();
    }
}