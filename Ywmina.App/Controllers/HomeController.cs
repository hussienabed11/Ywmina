using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.Entites;
using Ywmina.Core.Interface;

namespace Ywmina.App.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;

        public HomeController(ILogger<HomeController> logger, IMapper mapper, AppDbContext db, UserManager<AppUser> userManager, IEmailService emailService)
        {
            _logger = logger;
            _mapper = mapper;
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null && await _userManager.IsInRoleAsync(user, "Company"))
                {
                    var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
                    ViewBag.CompanyStatus = company?.Status.ToString();
                }
            }
            else
            {
                ViewBag.CompanyStatus = null; // عشان لو مش عامل Login
            }
            return View();
        }
        public async Task<IActionResult> Meet()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null && await _userManager.IsInRoleAsync(user, "Company"))
                {
                    var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
                    ViewBag.CompanyStatus = company?.Status.ToString();
                }
            }
            else
            {
                ViewBag.CompanyStatus = null; // عشان لو مش عامل Login
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddSubscription([FromBody] SubscriptionDto subscriptionDto)
        {
            if (subscriptionDto == null || string.IsNullOrEmpty(subscriptionDto.Email))
                return BadRequest(new { success = false, message = "Email is required." });

            var subscription = _mapper.Map<Subscription>(subscriptionDto);
            await _db.AddAsync(subscription);
            await _db.SaveChangesAsync();

            try
            {

                var To = subscriptionDto.Email;
                var Subject = "Welcome to Ywmina!";
                var Body = $@"
<div style='font-family: Segoe UI, Arial, sans-serif; background-color: #f6f8fa; padding: 40px 0; text-align: center;'>
    <div style='max-width: 600px; margin: auto; background-color: #ffffff; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.08); padding: 40px;'>
        
        <h2 style='color: #333; margin-bottom: 15px;'>Thank you for joining <span style='color: #5AE0C5;'>Early Access!</span></h2>
        
        <p style='font-size: 16px; color: #555; line-height: 1.8; margin-bottom: 30px;'>
            We're thrilled to have you on board! 🎉<br/>
            You'll now receive the latest updates, news, and exclusive previews from <strong style='color:#5AE0C5;'>YWMINA</strong> directly to your inbox.
        </p>

        <a href='https://ywmina.com' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:14px 35px; border-radius:6px; display:inline-block; font-weight:600; letter-spacing:0.5px;'>
           Visit Our Website
        </a>

        <p style='font-size:14px; color:#777; margin-top:40px;'>
            If you didn’t subscribe, you can safely ignore this email.
        </p>

        <hr style='border:none; border-top:1px solid #eee; margin:30px 0;' />
        
        <p style='font-size:13px; color:#aaa; margin:0;'>© 2025 YWMINA Team</p>
    </div>
</div>";


                await Task.Run(() => _emailService.SendEmailAsync(To, Subject, Body));
            }
            catch
            {
            }

            return Json(new { success = true, message = "Thank you for joining early access!" });
        }



        public IActionResult SetLanguage(string culture, string returnUrl = "/")
        {
            Response.Cookies.Append(
                "culture",
                culture,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1), 
                    IsEssential = true, 
                    HttpOnly = false,
                    Secure = false 
                });

            return LocalRedirect(returnUrl);
        }
    }
}
