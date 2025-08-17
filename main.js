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
  AOS.init({
    duration: 1000, // مدة الانيميشن بالمللي ثانية
    once: true // يشغل الانيميشن مرة واحدة فقط عند النزول
  });
  