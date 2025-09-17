using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.App.Controllers
{
    public class AuthController : Controller
    {

        private readonly IAuthService _authService;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(IAuthService authService, SignInManager<AppUser> signInManager)
        {
            _authService = authService;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var signIn = await _signInManager.PasswordSignInAsync(dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: false);
            if (!signIn.Succeeded) return Unauthorized();

            var user = await _authService.FindByEmailAsync(dto.Email);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> RegisterAgent()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAgent([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAgentAsync(dto);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Registered Successfully" });
        }



        [HttpGet]
        public async Task<IActionResult> RegisterCompany()
        {
            return View();
        }
    }
}
