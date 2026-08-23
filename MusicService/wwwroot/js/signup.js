document.getElementById('signupForm').addEventListener('submit', async function (e) {
    e.preventDefault(); // Останавливаем стандартную перезагрузку страницы

    // Получаем значения из полей
    const username = document.getElementById('username').value;
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;

    const errorMsg = document.getElementById('errorMsg');
    const successMsg = document.getElementById('successMsg');

    // Прячем старые сообщения
    errorMsg.style.display = 'none';
    successMsg.style.display = 'none';

    try {
        // Отправляем POST запрос на наш C# контроллер
        const response = await fetch('/signup', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                UserName: username,
                UserEmail: email,
                UserPassword: password
            })
        });

        const data = await response.json();

        if (response.ok) {
            // Если регистрация прошла успешно
            successMsg.textContent = data.message || 'Успешно!';
            successMsg.style.display = 'block';
            this.reset(); // Очищаем форму

            // Через 2 секунды перекидываем на главную (или на страницу логина)
            setTimeout(() => window.location.href = '/', 2000);
        } else {
            // Если C# вернул ошибку (например, email занят)
            errorMsg.textContent = data.message || 'Виникла помилка при реєстрації';
            errorMsg.style.display = 'block';
        }
    } catch (error) {
        errorMsg.textContent = 'Помилка з\'єднання з сервером. Перевірте консоль.';
        errorMsg.style.display = 'block';
        console.error(error);
    }
});