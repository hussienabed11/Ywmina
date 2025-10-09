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


        public AuthController(IAuthService authService, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, AppDbContext db, IConfiguration config, IEmailService emailService)
        {
            _authService = authService;
            _signInManager = signInManager;
            _userManager = userManager;
            _db = db;
            _config = config;
            _emailService = emailService;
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
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(dto);
            }

            // ✋ تحقق من تأكيد الإيميل
            //if (!user.EmailConfirmed)
            //{
            //    ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");
            //    return View(dto);
            //}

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

            var user = await _userManager.FindByEmailAsync(dto.Email);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var confirmationLink = Url.Action(
                "ConfirmEmail",
                "Auth",
                new { userId = user.Id, token = encodedToken },
                Request.Scheme
            );


            // إعداد الإيميل
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("YWMINA Support", "yourEmail@gmail.com"));
            emailMessage.To.Add(MailboxAddress.Parse(user.Email));
            emailMessage.Subject = "Confirm your YWMINA account";
            emailMessage.Body = new TextPart(TextFormat.Html)
            {
                Text = $@"
            <p>Hello {user.UserName},</p>
            <p>Welcome to YWMINA! Please confirm your email by clicking the link below:</p>
            <p><a href='{confirmationLink}'>Confirm My Account</a></p>
            <p>If you didn’t register, please ignore this email.</p>"
            };

            await _emailService.SendEmailAsync(
     user.Email,
     "Confirm your YWMINA account",
     $@"<p>Hello {user.UserName},</p>
       <p>Welcome to YWMINA! Please confirm your email by clicking below:</p>
       <p><a href='{confirmationLink}'>Confirm My Account</a></p>
       <p>If you didn’t register, please ignore this email.</p>"
 );

            return Ok(new
            {
                message = "Registration successful! A confirmation link has been sent to your email. Please verify your email before logging in."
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
        <p>Hello {user.UserName},</p>
        <p>Welcome to YWMINA! Please confirm your email by clicking below:</p>
        <p><a href='{confirmationLink}'>Confirm My Account</a></p>
        <p>If you didn’t register, please ignore this email.</p>";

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
                return BadRequest("Invalid email confirmation link.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            token = System.Web.HttpUtility.UrlDecode(token);
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                TempData["Message"] = "Email confirmed successfully! You can now log in.";
                return RedirectToAction("Login");
            }

            return BadRequest("Error confirming email.");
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
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SendResetLink(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                TempData["Message"] = "No user found with this email.";
                return RedirectToAction("ForgotPassword");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = System.Web.HttpUtility.UrlEncode(token);

            var resetLink = Url.Action(
                "ResetPassword",
                "Auth",
                new { email = user.Email, token = encodedToken },
                Request.Scheme
            );

            // ✅ نقرأ الإعدادات من appsettings.json
            var emailSettings = _config.GetSection("EmailSettings");
            var smtpServer = emailSettings["SmtpServer"];
            var port = int.Parse(emailSettings["Port"]);
            var username = emailSettings["Username"];
            var password = emailSettings["Password"];
            var senderName = emailSettings["SenderName"];
            var senderEmail = emailSettings["SenderEmail"];

            // ✅ نستخدم القيم اللي فوق هنا بدل الكتابة اليدوية
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(senderName, senderEmail));
            emailMessage.To.Add(MailboxAddress.Parse(user.Email));
            emailMessage.Subject = "Reset your Ywmina password";

            var builder = new BodyBuilder
            {
                HtmlBody = $@"
<div style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 30px;'>
    <div style='max-width: 600px; margin: auto; background-color: #fff; border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); padding: 25px;'>
        <h2 style='color: #333; text-align: center;'>Password Reset Request</h2>
        <p style='font-size: 16px; color: #555;'>Hello <strong>{user.UserName}</strong>,</p>
        <p style='font-size: 16px; color: #555;'>
            You recently requested to reset your password. Click the button below to continue:
        </p>

        <div style='text-align: center; margin: 30px 0;'>
            <a href='{resetLink}' 
               style='background-color: #e74818; color: white; text-decoration: none; padding: 12px 25px; border-radius: 8px; font-size: 16px; display: inline-block;'>
                Reset Password
            </a>
        </div>

        <p style='font-size: 14px; color: #777;'>
            If you didn’t request this password reset, you can safely ignore this email.
        </p>

        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;'>

        <p style='font-size: 12px; color: #aaa; text-align: center;'>
            © {DateTime.Now.Year} Ywmina. All rights reserved.
        </p>
    </div>
</div>"

            };

            emailMessage.Body = builder.ToMessageBody();

            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            await smtp.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(username, password);
            await smtp.SendAsync(emailMessage);
            await smtp.DisconnectAsync(true);

            TempData["Message"] = "Reset link sent! Check your email inbox.";
            return RedirectToAction("ForgotPassword");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
                return BadRequest("Invalid password reset link.");

            ViewBag.Email = email;
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(string email, string token, string newPassword)
        {
            if (token != null)
                token = System.Web.HttpUtility.UrlDecode(token);

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ViewBag.Message = "Invalid user.";
                return View();
            }

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                ViewBag.Message = "Error resetting password: " + errors;
                ViewBag.Email = email;
                ViewBag.Token = token;
                return View();
            }

            TempData["Message"] = "Password reset successfully! Please login.";
            return RedirectToAction("Login");
        }


    }
}
