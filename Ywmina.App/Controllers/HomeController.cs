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
<div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; padding: 20px;'>
    <h2 style='color: #5AE0C5; margin-bottom: 15px;'>Thank you for joining Early Access!</h2>
    <p style='font-size: 16px; margin-bottom: 25px;'>
        We're excited to have you on board. You'll receive all the latest updates and news from us directly in your inbox.
    </p>
    <p style='text-align: center;'>
        <a href='https://ywmina.com' 
           style='background-color:#5AE0C5; color:#fff; text-decoration:none; padding:12px 25px; border-radius:5px; font-weight:bold; display:inline-block;'>
           Visit Our Website
        </a>
    </p>
    <hr style='border:none; border-top:1px solid #eee; margin:30px 0;'/>
    <p style='font-size:12px; color:#888; text-align:center;'>YWMINA Team</p>
</div>";

                await _emailService.SendEmailAsync(To, Subject, Body);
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
