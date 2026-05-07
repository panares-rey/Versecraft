// User dropdown toggle
function toggleMenu(btn) {
    var dropdown = btn.parentElement.querySelector('.vc-dropdown');
    if (!dropdown) return;
    dropdown.classList.toggle('open');
}

// Close dropdown on outside click
document.addEventListener('click', function (e) {
    if (!e.target.closest('.vc-user-menu')) {
        document.querySelectorAll('.vc-dropdown').forEach(function (d) {
            d.classList.remove('open');
        });
    }
});

// Auto-dismiss toasts after 4 seconds
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.vc-toast').forEach(function (toast) {
        setTimeout(function () {
            toast.style.opacity = '0';
            toast.style.transition = 'opacity .5s ease';
            setTimeout(function () { toast.remove(); }, 500);
        }, 4000);
    });
});

// Stagger product card animations
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.product-card').forEach(function (card, i) {
        card.style.animationDelay = (i * 0.06) + 's';
    });
});
