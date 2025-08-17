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
