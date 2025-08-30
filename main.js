      const toggleBtn = document.getElementById("langToggle");
      const menu = document.getElementById("langMenu");
      const options = document.querySelectorAll(".lang-option");
      
    document.addEventListener("DOMContentLoaded", function () {
  function setupDropdown(toggleId, menuId) {
    const langToggle = document.getElementById(toggleId);
    const langMenu = document.getElementById(menuId);

    if (langToggle) {
      langToggle.addEventListener("click", function (e) {
        e.stopPropagation();
        langMenu.classList.toggle("show");
      });

      document.addEventListener("click", function () {
        langMenu.classList.remove("show");
      });
    }
  }

  setupDropdown("langToggle", "langMenu");           // desktop
  setupDropdown("langToggleMobile", "langMenuMobile"); // mobile
});

const swiper = new Swiper(".myPartnersSwiper", {
  loop: true,
  centeredSlides: true,
  spaceBetween: 30,
  slidesPerView: 1, // الموبايل
  breakpoints: {
    768: { slidesPerView: 2 },
    1024: { slidesPerView: 3 },
  },
  pagination: {
    el: ".swiper-pagination",
    clickable: true,
    dynamicBullets: true, // عشان النقطة الـ active تبقى في النص
  },
});


  AOS.init({
  duration: 1500, 
  easing: 'ease-in-out', 
  delay: 100, 
  once: false, 
  mirror: false,
});
  function scrollToTop() {
    window.scrollTo({
      top: 0,
      behavior: 'smooth' 
    });
  }
  