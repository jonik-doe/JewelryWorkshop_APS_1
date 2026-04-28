// =============================================
// SITE.JS - ОБЩИЕ СКРИПТЫ
// =============================================

// Автоматическое скрытие уведомлений через 5 секунд
document.addEventListener('DOMContentLoaded', function () {
    setTimeout(function () {
        var alerts = document.querySelectorAll('.alert');
        alerts.forEach(function (alert) {
            var bsAlert = new bootstrap.Alert(alert);
            setTimeout(function () {
                bsAlert.close();
            }, 5000);
        });
    }, 1000);
});

// Подтверждение удаления
function confirmDelete(message) {
    return confirm(message || 'Вы уверены, что хотите удалить этот элемент?');
}

// Форматирование цены
function formatPrice(price) {
    return new Intl.NumberFormat('ru-RU').format(price) + ' ₽';
}

// Обновление количества товара в корзине
function updateCartBadge() {
    fetch('/Cart/GetCount')
        .then(response => response.json())
        .then(data => {
            var badge = document.querySelector('.cart-badge');
            if (badge) {
                badge.textContent = data.count;
                badge.style.display = data.count > 0 ? 'inline-block' : 'none';
            }
        });
}