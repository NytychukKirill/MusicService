// Находим модальное окно в HTML по его ID
const modal = document.getElementById('authModal');

// Функция для показа окна
function showAuthModal() {
    modal.style.display = 'block';

    // Небольшая задержка для плавного CSS-перехода (opacity и transform)
    setTimeout(() => {
        modal.classList.add('show');
    }, 10);
}

// Функция для скрытия окна
function hideAuthModal() {
    modal.classList.remove('show');

    // Ждем окончания анимации (0.3s из CSS) перед тем как полностью скрыть элемент
    setTimeout(() => {
        modal.style.display = 'none';
    }, 300);
}

// Закрытие окна по клику вне его области (по темному фону)
window.onclick = function (event) {
    if (event.target === modal) {
        hideAuthModal();
    }
}