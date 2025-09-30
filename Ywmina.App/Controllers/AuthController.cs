using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO;
using Ywmina.Infrastructure.Entites;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.App.Controllers
{
    public class AuthController : Controller
    {

        private readonly IAuthService _authService;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _db;

        public AuthController(IAuthService authService, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, AppDbContext db)
        {
            _authService = authService;
            _signInManager = signInManager;
            _userManager = userManager;
            _db = db;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var login_VM = new LoginDto()
            {
                ReturnUrl = returnUrl,
            };
            return View(login_VM);
        }
        public IActionResult LoginWithGoogle()
        {
            return Challenge(new AuthenticationProperties { RedirectUri = "/" },
                GoogleDefaults.AuthenticationScheme);
        }


        // 👇 Google يرجع هنا بعد التفويض
        public async Task<IActionResult> GoogleResponse()
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            if (!authenticateResult.Succeeded)
            {
                // فشل التفويض
                return RedirectToAction("Login");
            }

            // خد بيانات المستخدم
            var email = authenticateResult.Principal.FindFirstValue(ClaimTypes.Email);
            var name = authenticateResult.Principal.FindFirstValue(ClaimTypes.Name);

            // إذا كنت تستخدم Identity، ابحث أو أنشئ مستخدم
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
                await _userManager.CreateAsync(user);
            }

            // 👇 احفظ الـ refresh_token في قاعدة البيانات (اختياري)
            var refreshToken = authenticateResult.Properties.GetTokenValue("refresh_token");
            if (!string.IsNullOrEmpty(refreshToken))
            {
                // لو عندك حقل GoogleRefreshToken في IdentityUser
                user.GoogleRefreshToken = refreshToken;
                await _userManager.UpdateAsync(user);
            }

            // سجّل دخول المستخدم
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                authenticateResult.Principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> ExternalLogin(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Auth", new { ReturnUrl = returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var finduser = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);

            // 👇 خد الـ Refresh Token
            var refreshToken = info.AuthenticationTokens
                .FirstOrDefault(t => t.Name == "refresh_token")?.Value;

            if (finduser != null)
            {
                // 👇 احفظ الـ Refresh Token لو موجود
                if (!string.IsNullOrEmpty(refreshToken) && finduser.GoogleRefreshToken != refreshToken)
                {
                    finduser.GoogleRefreshToken = refreshToken;
                 //   finduser.GoogleRefreshTokenExpiry = DateTime.UtcNow.AddYears(1);
                    await _userManager.UpdateAsync(finduser);
                }

                await _signInManager.SignInAsync(finduser, isPersistent: false);

                var roles = await _userManager.GetRolesAsync(finduser);
                if (roles.Contains("Admin"))
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                var fullName = info.Principal.FindFirstValue(ClaimTypes.Name);

                int atIndex = email.IndexOf('@');
                string username = email.Substring(0, atIndex);

                if (email != null)
                {
                    var user = new AppUser
                    {
                        UserName = username,
                        Email = email,
                        FullName = fullName,
                        EmailConfirmed = true,
                        GoogleRefreshToken = refreshToken, // ← احفظه هنا
                     //   GoogleRefreshTokenExpiry = refreshToken != null ? DateTime.UtcNow.AddYears(1) : (DateTime?)null
                    };

                    var createResult = await _userManager.CreateAsync(user);
                    if (createResult.Succeeded)
                    {
                        var roleResult = await _userManager.AddToRoleAsync(user, "Agent");
                        if (!roleResult.Succeeded)
                        {
                            foreach (var error in roleResult.Errors)
                            {
                                ModelState.AddModelError("", error.Description);
                            }
                            return View("Error");
                        }

                        await _userManager.AddLoginAsync(user, info);
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToAction("Index", "Home");
                    }
                }

                return RedirectToAction("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            // جلب اليوزر
            var user = await _userManager.FindByEmailAsync(dto.Email);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(dto);
            }

            // محاولة تسجيل الدخول
            var signIn = await _signInManager.PasswordSignInAsync(
                user,
                dto.Password,
                isPersistent: true,
                lockoutOnFailure: false
            );

            if (!signIn.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(dto);
            }

            // التوجيه بناءً على الرول
            if (await _userManager.IsInRoleAsync(user, "Agent"))
            {
                return RedirectToAction("Index", "AgentProfile");
            } 
            if (await _userManager.IsInRoleAsync(user, "Company"))
            {
                if (company?.Status != CompanyStatus.Approved)
                {
                    return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("Index", "CompanyProfile");
            }
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("ManageAgent", "Admin");
            }

            // لو مش Agent يروح الهوم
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

        [HttpPost]
        public async Task<IActionResult> RegisterCompany([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterCompanyAsync(dto);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Registered Successfully" });

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


    }
}
