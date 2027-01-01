// MedicalPark – shared UI interactions
document.addEventListener('DOMContentLoaded', function () {
  // Avatar dropdown toggle
  var avatar = document.querySelector('.header__userNavAvatar');
  var menu = document.querySelector('.dropdown-menu');

  if (avatar && menu) {
    avatar.addEventListener('click', function (e) {
      e.stopPropagation();
      menu.classList.toggle('show');
    });

    document.addEventListener('click', function (e) {
      if (!menu.contains(e.target) && !avatar.contains(e.target)) {
        menu.classList.remove('show');
      }
    });
  }

  // Stagger card entrance animations
  document.querySelectorAll('.card-box, .option-box').forEach(function (el, i) {
    el.style.animationDelay = (i * 0.07) + 's';
    el.style.animation = 'mpFadeUp 0.45s ease both';
  });
});
