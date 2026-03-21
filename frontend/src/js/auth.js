document.addEventListener('DOMContentLoaded', () => {
    const loginForm = document.getElementById('loginForm');
    if (loginForm) handleLoginPage();

    const registerForm = document.getElementById('registerForm');
    if (registerForm) handleRegisterPage();

    if (document.querySelector('.sidebar')) checkAuthentication();
});

const handleLoginPage = () => {
    const form = document.getElementById('loginForm');
    const errorDiv = document.getElementById('loginError');

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        errorDiv.textContent = '';

        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;

        if (!username || !password) {
            errorDiv.textContent = 'Please fill in all fields';
            return;
        }

        const result = await API.login(username, password);
        if (result.success) {
            window.location.href = 'dashboard.html';
        } else {
            errorDiv.textContent = result.error;
        }
    });
};

const handleRegisterPage = () => {
    const form = document.getElementById('registerForm');
    const errorDiv = document.getElementById('registerError');

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        errorDiv.textContent = '';

        const firstName = document.getElementById('firstName').value;
        const lastName = document.getElementById('lastName').value;
        const email = document.getElementById('email').value;
        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;

        if (!firstName || !lastName || !email || !username || !password) {
            errorDiv.textContent = 'Please fill in all fields';
            return;
        }

        if (password.length < 6) {
            errorDiv.textContent = 'Password must be at least 6 characters';
            return;
        }

        const result = await API.register({
            firstName, lastName, email, username, password
        });

        if (result.success) {
            window.location.href = 'dashboard.html';
        } else {
            errorDiv.textContent = result.error;
        }
    });
};

const checkAuthentication = () => {
    const currentUser = localStorage.getItem('currentUser');
    if (!currentUser) {
        window.location.href = 'index.html';
        return;
    }

    const user = JSON.parse(currentUser);
    const profileName = document.getElementById('profileName');
    if (profileName) profileName.textContent = user.firstName || user.username;
};