using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;
using Ywmina.Infrastructure.Entites;
using Microsoft.AspNetCore.Http;

namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ICompanyService _companyService;

        public CompanyProfileController(UserManager<AppUser> userManager, ICompanyService companyService)
        {
            _userManager = userManager;
            _companyService = companyService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserIdAsync(userId);

            if (company != null)
            {
                ViewBag.CompanyName = company.CompanyName;
                ViewBag.Industry = company.Industry;
                ViewBag.City = company.City;
                ViewBag.Country = company.Country;
                ViewBag.LinkedInUrl = company.LinkedInUrl;
                ViewBag.WebsiteUrl = company.WebsiteUrl;
                ViewBag.LogoPath = company.LogoPath;
                ViewBag.Status = company.Status;
            }

            return View();
        }

        // ===== STEP 1: General Info =====
        [HttpPost]
        public async Task<IActionResult> SaveStep1([FromBody] CompanyGeneralInfoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserIdAsync(userId);

            var profileDto = new CompanyProfileDto
            {
                GeneralInfo = dto,
                LinkedInUrl = null,
                WebsiteUrl = null
            };

            if (company == null)
                await _companyService.RegisterCompanyAsync(profileDto, userId);
            else
                await _companyService.UpdateCompanyAsync(userId, profileDto);

            return Json(new { success = true, message = "Step 1 saved" });
        }

        // ===== STEP 2: Logo + Links =====
        [HttpPost]
        public async Task<IActionResult> SaveStep2()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var form = Request.Form;

                var dto = new CompanyProfileDto
                {
                    GeneralInfo = new CompanyGeneralInfoDto
                    {
                        CompanyName = form["CompanyName"],
                        Industry = form["Industry"],
                        City = form["City"],
                        Country = form["Country"]
                    },
                    LinkedInUrl = form["LinkedInUrl"],
                    WebsiteUrl = form["WebsiteUrl"]
                };

                IFormFile? logoFile = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                await _companyService.UpdateCompanyAsync(userId, dto, logoFile);

                return Json(new
                {
                    success = true,
                    message = "Company profile completed! Please wait for admin approval.",
                    redirectUrl = Url.Action("PendingApproval")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new[] { "An error occurred: " + ex.Message } });
            }
        }

        public IActionResult PendingApproval()
        {
            return View();
        }
    }
}
