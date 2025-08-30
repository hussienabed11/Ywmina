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
  slidesPerView: 1, // افتراضي للموبايل
  watchOverflow: true, // لو عدد السلايدات قليل يخليه يتوقف
  pagination: {
    el: ".swiper-pagination",
    clickable: true,
    dynamicBullets: true,
  },
  breakpoints: {
    // موبايل صغير
    0: {
      slidesPerView: 1,
      spaceBetween: 20
    },
    // موبايل كبير / تابلت صغير
    768: {
      slidesPerView: 2,
      spaceBetween: 24
    },
    // من 1024 وطالع نعتبره "دسكتوب" ونطبق نفس السلوك على 1024, 1180, 1366
    1024: {
      slidesPerView: 3,
      spaceBetween: 30
    },
    1180: {
      slidesPerView: 3,
      spaceBetween: 36
    },
    1366: {
      slidesPerView: 3,
      spaceBetween: 40
    }
    // لو حبيت تضيف 1400+ ممكن تزود هنا
  }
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
  