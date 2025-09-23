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
            var user = await _userManager.FindByIdAsync(userId);

            if (company != null)
            {
                ViewBag.CompanyName = user?.CompanyName; 
                ViewBag.Industry = company.Industry;
                ViewBag.City = company.City;
                ViewBag.Country = company.Country;
                ViewBag.About = company.About; 
                ViewBag.OwnerFullName = company.OwnerFullName; 
                ViewBag.OwnerPhone = company.OwnerPhone; 

                ViewBag.CompanyLegalName = company.CompanyLegalName;
                ViewBag.StreetAddress = company.StreetAddress;
                ViewBag.PostalCode = company.PostalCode; 
                ViewBag.LegalCity = company.LegalCity;
                ViewBag.LegalCountry = company.LegalCountry; 
                ViewBag.LinkedInUrl = company.LinkedInUrl;
                ViewBag.WebsiteUrl = company.WebsiteUrl;
                ViewBag.VATNumber = company.VATNumber; 

                ViewBag.Status = company.Status;
            }

            return View();
        }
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

            // جيب الـ User واحفظ CompanyName فيه
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(dto.CompanyName))
            {
                user.CompanyName = dto.CompanyName;
                await _userManager.UpdateAsync(user);
            }

            var profileDto = new CompanyProfileDto
            {
                GeneralInfo = new CompanyGeneralInfoDto
                {
                    CompanyName = dto.CompanyName, // ← أضفناه
                    Industry = dto.Industry,
                    City = dto.City,
                    Country = dto.Country,
                    About = dto.About,
                    OwnerFullName = dto.OwnerFullName,
                    OwnerPhone = dto.OwnerPhone
                },
                LegalInfo = null
            };

            var company = await _companyService.GetCompanyByUserIdAsync(userId);
            if (company == null)
                await _companyService.RegisterCompanyAsync(profileDto, userId);
            else
                await _companyService.UpdateCompanyAsync(userId, profileDto);

            return Json(new { success = true, message = "Step 1 saved" });
        }


        [HttpPost]
        public async Task<IActionResult> SaveStep2()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var form = Request.Form;

                var legalDto = new CompanyLegalInfoDto
                {
                    CompanyLegalName = form["CompanyLegalName"],
                    StreetAddress = form["StreetAddress"],
                    PostalCode = form["PostalCode"],
                    LegalCity = form["LegalCity"],
                    LinkedInUrl = form["LinkedInUrl"],
                    WebsiteUrl = form["WebsiteUrl"],
                    LegalCountry = form["LegalCountry"],
                    VATNumber = form["VATNumber"]
                };

                var company = await _companyService.GetCompanyByUserIdAsync(userId);
                if (company == null)
                {
                    return Json(new { success = false, errors = new[] { "Please complete Step 1 first." } });
                }

                var profileDto = new CompanyProfileDto
                {
                    GeneralInfo = new CompanyGeneralInfoDto
                    {
                        CompanyName = company.AppUser?.CompanyName,
                        Industry = company.Industry,
                        City = company.City,
                        Country = company.Country,
                        About = company.About,
                        OwnerFullName = company.OwnerFullName,
                        OwnerPhone = company.OwnerPhone
                    },
                    LegalInfo = legalDto,
                    LinkedInUrl = form["LinkedInUrl"],
                    WebsiteUrl = form["WebsiteUrl"]
                };

                await _companyService.UpdateCompanyAsync(userId, profileDto);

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
