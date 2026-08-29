document.addEventListener('DOMContentLoaded', async () => {
    const token = localStorage.getItem('jwtToken');
    const errorMsg = document.getElementById('errorMsg');
    const profileData = document.getElementById('profileData');
    const profileTitle = document.getElementById('profileTitle');

    // Если токена нет - на выход
    if (!token) {
        window.location.href = '/login.html';
        return;
    }

    // ЧИТАЕМ ID ИЗ URL (например, достаем "123" из "/profile/123")
    const pathParts = window.location.pathname.split('/');
    const profileIdFromUrl = pathParts[pathParts.length - 1];

    if (!profileIdFromUrl) {
        errorMsg.textContent = 'ID профілю не вказано в URL';
        errorMsg.style.display = 'block';
        return;
    }

    // Делаем запрос к нашему API-контроллеру (обрати внимание на префикс /api/)
    try {
        const response = await fetch(`/api/profile/${profileIdFromUrl}`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const data = await response.json();

        if (response.ok) {
            // Если мы зашли к себе - пишем "Мій Профіль", если к чужому - "Профіль користувача"
            profileTitle.textContent = data.isOwner ? 'Мій Профіль' : 'Профіль користувача';

            document.getElementById('userIdDisplay').textContent = data.user.id;
            document.getElementById('userNameDisplay').textContent = data.user.name;

            if (data.isOwner && data.user.email) {
                document.getElementById('userEmailDisplay').textContent = data.user.email;
            } else {
                document.getElementById('emailContainer').style.display = 'none';
            }

            profileData.style.display = 'block';
        } else {
            errorMsg.textContent = data.message || 'Помилка завантаження профілю';
            errorMsg.style.display = 'block';
        }
    } catch (error) {
        errorMsg.textContent = 'Помилка з\'єднання з сервером';
        errorMsg.style.display = 'block';
    }

    // Кнопка выхода
    document.getElementById('logoutBtn').addEventListener('click', () => {
        localStorage.removeItem('jwtToken');
        window.location.href = '/';
    });
});