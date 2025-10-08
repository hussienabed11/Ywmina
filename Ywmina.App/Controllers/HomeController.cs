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

namespace Ywmina.App.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ILogger<HomeController> logger, IMapper mapper, AppDbContext db, UserManager<AppUser> userManager)
        {
            _logger = logger;
            _mapper = mapper;
            _db = db;
            _userManager = userManager;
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
        public async Task<IActionResult> AddSubscription(SubscriptionDto subscriptionDto)
        {
            if (subscriptionDto == null || string.IsNullOrEmpty(subscriptionDto.Email))
                return BadRequest(new { success = false, message = "Email is required." });

            var subscription = _mapper.Map<Subscription>(subscriptionDto);
            await _db.AddAsync(subscription);
            await _db.SaveChangesAsync();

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
