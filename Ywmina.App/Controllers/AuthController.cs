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
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Net;
using Ywmina.Infrastructure.DTOS;

namespace Ywmina.App.Controllers
{
    public class AuthController : Controller
    {

        private readonly IAuthService _authService;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthController> _logger;


        public AuthController(IAuthService authService, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, AppDbContext db, IConfiguration config, IEmailService emailService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _signInManager = signInManager;
            _userManager = userManager;
            _db = db;
            _config = config;
            _emailService = emailService;
            _logger = logger;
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
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                // البريد مش موجود → منع الدخول
                TempData["LoginError"] = "Email not registered. Please sign up first.";
                return RedirectToAction(nameof(Login));
            }

            // حفظ الـ Refresh Token لو موجود
            var refreshToken = info.AuthenticationTokens
                .FirstOrDefault(t => t.Name == "refresh_token")?.Value;

            if (!string.IsNullOrEmpty(refreshToken) && user.GoogleRefreshToken != refreshToken)
            {
                user.GoogleRefreshToken = refreshToken;
                await _userManager.UpdateAsync(user);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            // توجيه حسب الرول
            if (await _userManager.IsInRoleAsync(user, "Agent"))
            {
                return RedirectToAction("Index", "AgentProfile");
            }
            if (await _userManager.IsInRoleAsync(user, "Company"))
            {
                var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
                if (company?.Status != CompanyStatus.Approved)
                {
                    return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("Index", "CompanyProfile");
            }
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            // أي حالة غير متوقعة
            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            // جلب اليوزر
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(dto);
            }

            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = System.Web.HttpUtility.UrlEncode(token);

                var confirmationLink = Url.Action(
                    "ConfirmEmail",
                    "Auth",
                    new { userId = user.Id, token = encodedToken },
                    Request.Scheme
                );


                var emailBody = $@"
<div style='font-family:Segoe UI, Arial, sans-serif; background-color:#f6f8fa; padding:40px 0; text-align:center;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:10px; box-shadow:0 2px 10px rgba(0,0,0,0.1); padding:40px;'>
        
        
        <h2 style='color:#333; margin-bottom:10px;'>Hello <span style='color:#5AE0C5;'>{user.FullName}</span>,</h2>
        <p style='color:#555; font-size:16px; line-height:1.7; margin-bottom:30px;'>
            Welcome to <strong style='color:#5AE0C5;'>YWMINA</strong>!<br/>
            Please confirm your email address to activate your account.
        </p>

        <a href='{confirmationLink}' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:14px 35px; border-radius:6px; display:inline-block; font-weight:600; letter-spacing:0.5px;'>
           Confirm My Account
        </a>

        <p style='color:#777; font-size:14px; margin-top:35px;'>
            If you didn’t register, you can safely ignore this email.
        </p>

        <hr style='border:none; border-top:1px solid #eee; margin:30px 0;'/>
        
        <p style='font-size:13px; color:#aaa; margin:0;'>© 2025 YWMINA Support Team</p>
    </div>
</div>";

                await Task.Run(() => _emailService.SendEmailAsync(user.Email, "Confirm your YWMINA account", emailBody));
                return View(dto);
            }

            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            
                if (user.EmailConfirmed == false)
                {

                 }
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
                return RedirectToAction("Index", "Admin");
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

            var user = await _userManager.FindByEmailAsync(dto.Email);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = System.Web.HttpUtility.UrlEncode(token);

            var confirmationLink = Url.Action(
                "ConfirmEmail",
                "Auth",
                new { userId = user.Id, token = encodedToken },
                Request.Scheme
            );

            var emailBody = $@"
<div style='font-family:Segoe UI, Arial, sans-serif; background-color:#f6f8fa; padding:40px 0; text-align:center;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:10px; box-shadow:0 2px 10px rgba(0,0,0,0.1); padding:40px;'>
        
        
        <h2 style='color:#333; margin-bottom:10px;'>Hello <span style='color:#5AE0C5;'>{user.FullName}</span>,</h2>
        <p style='color:#555; font-size:16px; line-height:1.7; margin-bottom:30px;'>
            Welcome to <strong style='color:#5AE0C5;'>YWMINA</strong>!<br/>
            Please confirm your email address to activate your account.
        </p>

        <a href='{confirmationLink}' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:14px 35px; border-radius:6px; display:inline-block; font-weight:600; letter-spacing:0.5px;'>
           Confirm My Account
        </a>

        <p style='color:#777; font-size:14px; margin-top:35px;'>
            If you didn’t register, you can safely ignore this email.
        </p>

        <hr style='border:none; border-top:1px solid #eee; margin:30px 0;'/>
        
        <p style='font-size:13px; color:#aaa; margin:0;'>© 2025 YWMINA Support Team</p>
    </div>
</div>";


            await Task.Run(() => _emailService.SendEmailAsync(user.Email, "Confirm your YWMINA account", emailBody));

            // إعادة النتيجة
            return Ok(new
            {
                message = " Registration successful! A confirmation link has been sent to your email. Please verify your email before logging in."
            });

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
                return BadRequest(new { message = "Invalid data" });

            var result = await _authService.RegisterCompanyAsync(dto);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(new { message = "Registration failed: " + errors });
            }

            var user = await _userManager.FindByEmailAsync(dto.Email);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = System.Web.HttpUtility.UrlEncode(token);

            var confirmationLink = Url.Action(
                "ConfirmEmail",
                "Auth",
                new { userId = user.Id, token = encodedToken },
                Request.Scheme
            );


            var emailBody = $@"
<div style='font-family:Segoe UI, Arial, sans-serif; background-color:#f6f8fa; padding:40px 0; text-align:center;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:10px; box-shadow:0 2px 10px rgba(0,0,0,0.1); padding:40px;'>
        
        
        <h2 style='color:#333; margin-bottom:10px;'>Hello <span style='color:#5AE0C5;'>{user.FullName}</span>,</h2>
        <p style='color:#555; font-size:16px; line-height:1.7; margin-bottom:30px;'>
            Welcome to <strong style='color:#5AE0C5;'>YWMINA</strong>!<br/>
            Please confirm your email address to activate your account.
        </p>

        <a href='{confirmationLink}' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:14px 35px; border-radius:6px; display:inline-block; font-weight:600; letter-spacing:0.5px;'>
           Confirm My Account
        </a>

        <p style='color:#777; font-size:14px; margin-top:35px;'>
            If you didn’t register, you can safely ignore this email.
        </p>

        <hr style='border:none; border-top:1px solid #eee; margin:30px 0;'/>
        
        <p style='font-size:13px; color:#aaa; margin:0;'>© 2025 YWMINA Support Team</p>
    </div>
</div>";

            await Task.Run(() => _emailService.SendEmailAsync(user.Email, "Confirm your YWMINA account", emailBody));

            return Ok(new
            {
                message = "Registration successful! A confirmation link has been sent to your email. Please verify your email before logging in."
            });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                ViewBag.IsSuccess = false;
                ViewBag.Message = "Invalid email confirmation link.";
                return View();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                ViewBag.IsSuccess = false;
                ViewBag.Message = "User not found.";
                return View();
            }

            try
            {
                token = token.Replace(' ', '+'); // مهم لتعويض الفراغات
                token = System.Web.HttpUtility.UrlDecode(token);

                var result = await _userManager.ConfirmEmailAsync(user, token);

                if (result.Succeeded)
                {
                    ViewBag.IsSuccess = true;
                    ViewBag.Message = "Email confirmed successfully! You can now log in.";
                }
                else
                {
                    ViewBag.IsSuccess = false;
                    ViewBag.Message = string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                ViewBag.IsSuccess = false;
                ViewBag.Message = $"Exception: {ex.Message}";
            }

            return View();
        }







        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Message"] = "Please enter your email.";
                return RedirectToAction("ForgotPassword");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                TempData["Message"] = "this email not exists !";
                return RedirectToAction("ForgotPassword");
            }

            // إنشاء توكن
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // توليد رابط إعادة التعيين
            var resetLink = Url.Action("ResetPassword", "Auth", new { token, email = user.Email }, Request.Scheme);

            // إرسال الإيميل
            await SendResetEmailAsync(user, resetLink);

            TempData["Message"] = "a reset link will be sent.";
            return RedirectToAction("ForgotPassword");
        }
        private async Task SendResetEmailAsync(AppUser user, string resetLink)
        {
            var settings = _config.GetSection("EmailSettings");
            var smtpServer = settings["SmtpServer"];
            var port = int.Parse(settings["Port"]);
            var username = settings["Username"];
            var password = settings["Password"];
            var senderName = settings["SenderName"];
            var senderEmail = settings["SenderEmail"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Reset Your Password - Ywmina";

            var builder = new BodyBuilder
            {
                HtmlBody = $@"
        <div style='font-family:Segoe UI,Arial,sans-serif;background:#f6f8fa;padding:40px;text-align:center;'>
            <div style='max-width:600px;margin:auto;background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,0.1);padding:30px;'>
                <h2 style='color:#5AE0C5;'>Password Reset Request</h2>
                <p style='color:#555;font-size:15px;'>Hello <strong>{WebUtility.HtmlEncode(user.FullName ?? user.UserName)}</strong>,</p>
                <p style='color:#555;font-size:15px;'>Click the button below to reset your password:</p>
                <a href='{resetLink}' style='display:inline-block;background:#5AE0C5;color:#fff;padding:12px 25px;border-radius:5px;text-decoration:none;margin:20px 0;'>Reset Password</a>
                <p style='font-size:13px;color:#888;'>If you didn’t request this, please ignore this email.</p>
                <hr style='margin:25px 0;border:none;border-top:1px solid #eee;'/>
                <p style='font-size:12px;color:#aaa;'>© {DateTime.Now.Year} Ywmina Support</p>
            </div>
        </div>"
            };

            message.Body = builder.ToMessageBody();

            try
            {
                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                await smtp.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(username, password);
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ في الـ Logs
                _logger.LogError(ex, "Error sending reset email");
            }
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                return BadRequest("Invalid password reset link.");

            var model = new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            };
            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return RedirectToAction("Login", "Auth"); // لا نكشف وجود الإيميل

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["Message"] = "Your password has been reset successfully!";
                return RedirectToAction("Login", "Auth");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

    }
}
