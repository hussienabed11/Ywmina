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
<div style='font-family: Arial, sans-serif; line-height:1.6; color:#333;'>
    <h2 style='color:#5AE0C5;'>Hello {user.FullName},</h2>
    <p>Welcome to <strong>YWMINA</strong>! Please confirm your email by clicking the button below:</p>
    <p style='text-align:center; margin:30px 0;'>
        <a href='{confirmationLink}' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:12px 25px; border-radius:5px; display:inline-block; font-weight:bold;'>
           Confirm My Account
        </a>
    </p>
    <p>If you didn’t register, please ignore this email.</p>
    <hr style='border:none; border-top:1px solid #eee; margin:20px 0;'/>
    <p style='font-size:12px; color:#888;'>YWMINA Support</p>
</div>";

                await _emailService.SendEmailAsync(user.Email, "Confirm your YWMINA account", emailBody);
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
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var confirmationLink = Url.Action(
                "ConfirmEmail",
                "Auth",
                new { userId = user.Id, token = encodedToken },
                Request.Scheme
            );


            // إعداد رسالة الإيميل
            var emailBody = $@"
    <p>Hello {user.FullName},</p>
    <p>Welcome to <strong>YWMINA</strong>! Please confirm your email by clicking the link below:</p>
    <p><a href='{confirmationLink}' style='color:#ffffff; background-color:#5AE0C5; padding:10px 15px; text-decoration:none; border-radius:5px;'>Confirm My Account</a></p>
    <p>If you didn’t register, please ignore this email.</p>
    <hr />
    <p style='font-size:12px; color:#888;'>YWMINA Support</p>
";

            // إذا تستخدم MimeKit مباشرة
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("YWMINA Support", "yourEmail@gmail.com"));
            emailMessage.To.Add(MailboxAddress.Parse(user.Email));
            emailMessage.Subject = "Confirm your YWMINA account";
            emailMessage.Body = new TextPart(TextFormat.Html) { Text = emailBody };

            // إرسال الإيميل باستخدام الخدمة
            await _emailService.SendEmailAsync(
                user.Email,
                "Confirm your YWMINA account",
                emailBody
            );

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
<div style='font-family: Arial, sans-serif; line-height:1.6; color:#333;'>
    <h2 style='color:#5AE0C5;'>Hello {user.FullName},</h2>
    <p>Welcome to <strong>YWMINA</strong>! Please confirm your email by clicking the button below:</p>
    <p style='text-align:center; margin:30px 0;'>
        <a href='{confirmationLink}' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:12px 25px; border-radius:5px; display:inline-block; font-weight:bold;'>
           Confirm My Account
        </a>
    </p>
    <p>If you didn’t register, please ignore this email.</p>
    <hr style='border:none; border-top:1px solid #eee; margin:20px 0;'/>
    <p style='font-size:12px; color:#888;'>YWMINA Support</p>
</div>";

            await _emailService.SendEmailAsync(user.Email, "Confirm your YWMINA account", emailBody);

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
        public async Task<IActionResult> SendResetLink(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                TempData["Message"] = "No user found with this email.";
                return RedirectToAction("ForgotPassword");
            }

            var resetLink = Url.Action("ResetPassword", "Auth", new { email = user.Email }, Request.Scheme);

            var userName = string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName;

            var settings = _config.GetSection("EmailSettings");
            var smtpServer = settings["SmtpServer"];
            var port = int.Parse(settings["Port"]);
            var username = settings["Username"];
            var password = settings["Password"];
            var senderName = settings["SenderName"];
            var senderEmail = settings["SenderEmail"];

            // ✉️ إنشاء الرسالة
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Reset Your Password - Ywmina";

            var builder = new BodyBuilder
            {
                HtmlBody = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
  <meta charset='UTF-8'>
  <title>Password Reset</title>
  <style>
    body {{
      font-family: 'Poppins', Arial, sans-serif;
      background-color: #f1f9f7;
      margin: 0; padding: 0;
    }}
    .email-container {{
      max-width: 550px;
      margin: 40px auto;
      background: #ffffff;
      border-radius: 15px;
      box-shadow: 0 4px 20px rgba(0,0,0,0.07);
      overflow: hidden;
      border-top: 5px solid #73c0b0;
    }}
    .header {{
      background: linear-gradient(135deg, #73c0b0, #68ad9e);
      padding: 25px;
      text-align: center;
      color: #fff;
    }}
    .header h2 {{
      margin: 0;
      font-size: 26px;
      font-weight: 600;
    }}
    .content {{
      padding: 35px 30px;
      color: #34564f;
      line-height: 1.7;
      text-align: center;
    }}
    .content p {{
      font-size: 15px;
      margin-bottom: 20px;
    }}
    .btn {{
      background: #73c0b0;
      color: #fff;
      text-decoration: none;
      padding: 12px 35px;
      border-radius: 8px;
      font-size: 16px;
      font-weight: 600;
      display: inline-block;
      margin: 25px 0;
      transition: all 0.3s ease;
    }}
    .btn:hover {{
      background: #68ad9e;
      transform: translateY(-2px);
    }}
    .footer {{
      background-color: #f8f9fa;
      padding: 20px;
      text-align: center;
      font-size: 13px;
      color: #5c9a8d;
      border-top: 1px solid #d4ebe7;
    }}
  </style>
</head>
<body>
  <div class='email-container'>
    <div class='header'>
      <h2>Ywmina Password Reset</h2>
    </div>
    <div class='content'>
      <p>Hi <strong>{WebUtility.HtmlEncode(userName)}</strong>,</p>
      <p>We received a request to reset your password. Click the button below to continue:</p>
      <a href='{resetLink}' class='btn'>Reset Password</a>
      <p>If you didn’t request this, please ignore this email.</p>
    </div>
    <div class='footer'>
      <p>© {DateTime.Now.Year} Ywmina. All rights reserved.</p>
    </div>
  </div>
</body>
</html>"
            };

            message.Body = builder.ToMessageBody();

            using var smtp = new MailKit.Net.Smtp.SmtpClient
            {
                Timeout = 10000 
            };
            await smtp.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(username, password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);

            TempData["Message"] = "Password reset link sent! Check your inbox.";
            return RedirectToAction("ForgotPassword");
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("Invalid password reset link.");

            ViewBag.Email = email;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return BadRequest("User not found.");

            // نحذف الباسورد القديم (لو موجود)
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                TempData["Message"] = "Error while removing old password.";
                return RedirectToAction("ResetPassword", new { email });
            }

            // نضيف الباسورد الجديد
            var addResult = await _userManager.AddPasswordAsync(user, newPassword);
            if (addResult.Succeeded)
            {
                TempData["Message"] = "Password changed successfully!";
                return RedirectToAction("Login", "Auth");
            }

            TempData["Message"] = "Failed to change password.";
            return RedirectToAction("ResetPassword", new { email });
        }



    }
}
