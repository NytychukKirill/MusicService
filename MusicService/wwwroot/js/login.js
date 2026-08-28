document.getElementById('loginForm').addEventListener('submit', async function (e) {
    e.preventDefault();

    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;
    const errorMsg = document.getElementById('errorMsg');
    const successMsg = document.getElementById('successMsg');

    errorMsg.style.display = 'none';
    successMsg.style.display = 'none';

    try {
        const response = await fetch('/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ UserEmail: email, UserPassword: password })
        });

        const data = await response.json();

        if (response.ok) {
            // СОХРАНЯЕМ ТОКЕН В ПАМЯТЬ БРАУЗЕРА
            localStorage.setItem('jwtToken', data.token);

            successMsg.textContent = data.message;
            successMsg.style.display = 'block';

            // Перекидываем на главную
            setTimeout(() => window.location.href = '/', 2000);
        } else { // <--- ДОБАВЛЕНА ЗАКРЫВАЮЩАЯ СКОБКА ЗДЕСЬ
            errorMsg.textContent = data.message || 'Помилка входу';
            errorMsg.style.display = 'block';
        }
    } catch (error) {
        errorMsg.textContent = 'Помилка з\'єднання з сервером.';
        errorMsg.style.display = 'block';
    }
});