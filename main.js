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
  slidesPerView: 1, 
  watchOverflow: true, 
  pagination: {
    el: ".swiper-pagination",
    clickable: true,
    dynamicBullets: true,
  },
  breakpoints: {
    0: {
      slidesPerView: 1,
      spaceBetween: 20
    },
    768: {
      slidesPerView: 2,
      spaceBetween: 24
    },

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

  }
});
// anmiate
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
    document.addEventListener("DOMContentLoaded", function () {
    const btnOffshore = document.querySelector(".btn-circle-1");
    const btnHiring = document.querySelector(".btn-circle-2");

    const offshoreCards = document.getElementById("offshore-cards");
    const hiringCards = document.getElementById("hiring-cards");

    function showSection(sectionToShow, sectionToHide, activeBtn, inactiveBtn) {
      sectionToHide.style.transition = "opacity 0.8s ease, transform 0.8s ease";
      sectionToHide.style.opacity = "0";
      sectionToHide.style.transform = "scale(0.9)";

      setTimeout(() => {
        sectionToHide.classList.add("d-none");
        sectionToShow.classList.remove("d-none");
        sectionToShow.style.transition = "none"; 
        sectionToShow.style.opacity = "0";
        sectionToShow.style.transform = "scale(0.9)";
        setTimeout(() => {
          sectionToShow.style.transition =
            "opacity 0.8s ease, transform 0.8s ease";
          sectionToShow.style.opacity = "1";
          sectionToShow.style.transform = "scale(1)";
        }, 50);
        activeBtn.classList.add("active");
        inactiveBtn.classList.remove("active");
        AOS.refreshHard();
      }, 400);
    }

    btnOffshore.addEventListener("click", () => {
      showSection(offshoreCards, hiringCards, btnOffshore, btnHiring);
    });

    btnHiring.addEventListener("click", () => {
      showSection(hiringCards, offshoreCards, btnHiring, btnOffshore);
    });
    offshoreCards.classList.remove("d-none");
    offshoreCards.style.transition = "opacity 0.8s ease, transform 0.8s ease";
    offshoreCards.style.opacity = "1";
    offshoreCards.style.transform = "scale(1)";
    btnOffshore.classList.add("active");
  });
document.addEventListener("DOMContentLoaded", function () {
  const btnOffshore = document.querySelector(".btn-circle-1");
  const btnHiring = document.querySelector(".btn-circle-2");

  const offshoreCards = document.getElementById("offshore-cards");
  const hiringCards = document.getElementById("hiring-cards");

  function showOffshore() {
    offshoreCards.classList.remove("d-none");
    hiringCards.classList.add("d-none");
    btnOffshore.classList.add("active");
    btnHiring.classList.remove("active");
  }

  function showHiring() {
    hiringCards.classList.remove("d-none");
    offshoreCards.classList.add("d-none");
    btnHiring.classList.add("active");
    btnOffshore.classList.remove("active");
  }

  btnOffshore.addEventListener("click", showOffshore);
  btnHiring.addEventListener("click", showHiring);
  showOffshore();
});


 const form = document.getElementById("contactForm");

  form.addEventListener("submit", function(e) {
    e.preventDefault();
    let isValid = true;

    // Reset كل رسائل الأخطاء
    document.querySelectorAll(".error-text").forEach(el => el.textContent = "");

    // Full Name
    const name = document.getElementById("fullName");
    if (name.value.trim().length < 3) {
      name.nextElementSibling.textContent = "Name must be at least 3 characters.";
      isValid = false;
    }

    // Email
    const email = document.getElementById("email");
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailPattern.test(email.value)) {
      email.nextElementSibling.textContent = "Please enter a valid email.";
      isValid = false;
    }

    // Phone
    const phone = document.getElementById("phone");
    const phonePattern = /^[0-9]{10,15}$/;
    if (!phonePattern.test(phone.value)) {
      phone.nextElementSibling.textContent = "Phone number must be 10-15 digits.";
      isValid = false;
    }

    // Date
    const date = document.getElementById("date");
    if (!date.value) {
      date.parentElement.nextElementSibling.textContent = "Please select a date.";
      isValid = false;
    }

    // Role
    const role = document.getElementById("role");
    if (!role.value) {
      role.nextElementSibling.textContent = "Please select a role.";
      isValid = false;
    }

    // Message
    const message = document.getElementById("message");
    if (message.value.trim().length < 10) {
      message.nextElementSibling.textContent = "Message must be at least 10 characters.";
      isValid = false;
    }
    if (isValid) {
      alert("Form submitted successfully!");
      form.reset();
    }
  });
  const buttons = document.querySelectorAll(".nav-btn");
const sections = document.querySelectorAll(".section");

buttons.forEach(btn => {
  btn.addEventListener("click", () => {
    buttons.forEach(b => b.classList.remove("active"));
    btn.classList.add("active");

    sections.forEach(sec => sec.classList.add("hidden"));
    const target = btn.getAttribute("data-target");
    document.getElementById(target).classList.remove("hidden");
  });
});
