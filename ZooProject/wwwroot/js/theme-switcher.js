function switchTheme(theme) {
    const themeLink = document.getElementById('theme-style');

    if (theme === 'dark') {
        themeLink.href = '/css/dark-theme.css';
        localStorage.setItem('theme', 'dark');
        document.body.setAttribute('data-theme', 'dark');
    } else {
        themeLink.href = '/css/light-theme.css';
        localStorage.setItem('theme', 'light');
        document.body.setAttribute('data-theme', 'light');
    }
}
function loadSavedTheme() {
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme) {
        switchTheme(savedTheme);
    } else {
        switchTheme('light');
    }
}
document.addEventListener('DOMContentLoaded', function () {
    loadSavedTheme();
});