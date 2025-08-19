      const toggleBtn = document.getElementById("langToggle");
      const menu = document.getElementById("langMenu");
      const options = document.querySelectorAll(".lang-option");
      
      toggleBtn.addEventListener("click", (e) => {
        e.stopPropagation(); 
        menu.classList.toggle("show");
      });
      options.forEach(option => {
        option.addEventListener("click", () => {
          menu.classList.remove("show");
        });
      });
      document.addEventListener("click", () => {
        menu.classList.remove("show");
      });

    const swiper = new Swiper(".myPartnersSwiper", {
       centeredSlides: true,
       slidesPerView: 1,
       slidesPerView: "auto",  
       spaceBetween: 20,
       centeredSlides: true,    
       loop: true, 
       pagination: {
       el: ".swiper-pagination",
       clickable: true,
      },
      navigation: {
      nextEl: ".swiper-button-next",
      prevEl: ".swiper-button-prev",
    },
    breakpoints: {
      768: { slidesPerView: 2 },
      1024: { slidesPerView: 3 },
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
      behavior: 'smooth' // يخليه يطلع بنعومة
    });
  }