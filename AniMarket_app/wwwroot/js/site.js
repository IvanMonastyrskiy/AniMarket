function scrollToCatalog() {
    window.scrollBy({
        top: 695,
        behavior: 'smooth'
    });
}

window.addEventListener('DOMContentLoaded', function () {
    const showToast = '@TempData["ShowToast"]' === 'true';
    if (showToast) {
        // Простое уведомление
        const toast = document.createElement('div');
        toast.textContent = 'Товар добавлен в корзину';
        toast.style.position = 'fixed';
        toast.style.bottom = '20px';
        toast.style.right = '20px';
        toast.style.padding = '12px 20px';
        toast.style.backgroundColor = '#28a745';
        toast.style.color = 'white';
        toast.style.borderRadius = '8px';
        toast.style.boxShadow = '0 2px 6px rgba(0,0,0,0.3)';
        toast.style.zIndex = '9999';
        toast.style.opacity = '1';
        toast.style.transition = 'opacity 0.5s ease';

        document.body.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            setTimeout(() => toast.remove(), 500);
        }, 2000); // Уведомление исчезнет через 2 секунды
    }
});