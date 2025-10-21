using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;
using Ywmina.Infrastructure.Entites;
using Microsoft.AspNetCore.Http;
using Ywmina.Core.Services;
using Ywmina.Infrastructure.DTOS.ManageCompanyDTO;
using Ywmina.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.Enum;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ICompanyService _companyService;
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAgentService _agentService;
        private readonly ILogger<CompanyProfileController> _logger = null;


        public CompanyProfileController(UserManager<AppUser> userManager, ICompanyService companyService, IWebHostEnvironment env, AppDbContext db, IHttpContextAccessor httpContextAccessor, IAgentService agentService, ILogger<CompanyProfileController> logger)
        {
            _userManager = userManager;
            _companyService = companyService;
            _env = env;
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _agentService = agentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserIdAsync(userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            var user = await _userManager.FindByIdAsync(userId);

            ViewBag.CompanyName = user?.FullName ?? "";
            ViewBag.ProfilePictureUrl = user?.ProfilePictureUrl ?? "";
            ViewBag.Industry = company?.Industry ?? "";
            ViewBag.City = company?.City ?? "";
            ViewBag.Country = company?.Country ?? "";
            ViewBag.About = company?.About ?? "";
            //ViewBag.OwnerFullName = company?.OwnerFullName ?? ""; 
            //ViewBag.OwnerPhone = company?.OwnerPhone ?? ""; 

            ViewBag.CompanyLegalName = company?.CompanyLegalName ?? "";
            ViewBag.StreetAddress = company?.StreetAddress ?? "";
            ViewBag.PostalCode = company?.PostalCode ?? "";
            ViewBag.LegalCity = company?.LegalCity ?? "";
            ViewBag.LegalCountry = company?.LegalCountry ?? "";
            ViewBag.LinkedInUrl = company?.LinkedInUrl ?? "";
            ViewBag.WebsiteUrl = company?.WebsiteUrl ?? "";
            ViewBag.VATNumber = company?.VATNumber ?? "";
            ViewBag.IsProfileCompleted = company?.AppUser.IsProfileCompleted;

            ViewBag.Status = company?.Status;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UploadProfilePicture(IFormFile ProfilePicture)
        {
            if (ProfilePicture == null || ProfilePicture.Length == 0)
            {
                return Json(new { success = false, message = "No file uploaded." });
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(userId);

                // لو فيه صورة قديمة — نمسحها
                if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "uploads", user.ProfilePictureUrl);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // نخزن الصورة الجديدة
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ProfilePicture.FileName)}";
                var filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProfilePicture.CopyToAsync(stream);
                }

                // نحفظ اسم الملف في الداتابيز
                user.ProfilePictureUrl = fileName;
                await _userManager.UpdateAsync(user);

                var imageUrl = $"/uploads/{fileName}";
                return Json(new { success = true, imageUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error uploading image: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveStep1(
     [FromForm] string CompanyName,
     [FromForm] string Industry,
     [FromForm] string City,
     [FromForm] string Country,
     [FromForm] string About,
     IFormFile ProfilePicture = null)
        {
            try
            {
                var userId2 = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var company2 = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId2);
                if (company2.Status != CompanyStatus.Approved)
                    return RedirectToAction("Meet", "Home");

                if (string.IsNullOrWhiteSpace(CompanyName))
                    return Json(new { success = false, errors = new[] { "Company name is required." } });

                var userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new { success = false, errors = new[] { "User not found." } });

                // رفع الصورة
                string profilePictureUrl = null;
                if (ProfilePicture != null && ProfilePicture.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var ext = Path.GetExtension(ProfilePicture.FileName).ToLower();
                    if (!allowedExtensions.Contains(ext))
                        return Json(new { success = false, errors = new[] { "Invalid file type." } });

                    if (ProfilePicture.Length > 5 * 1024 * 1024)
                        return Json(new { success = false, errors = new[] { "File too large." } });

                    // حذف الصورة القديمة
                    if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, "uploads", user.ProfilePictureUrl);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProfilePicture.CopyToAsync(stream);
                    }

                    user.ProfilePictureUrl = fileName;
                    profilePictureUrl = fileName;
                }

                user.FullName = CompanyName.Trim();
                await _userManager.UpdateAsync(user);

                // تحديث بيانات الشركة مباشرة من DbContext
                var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
                if (company != null)
                {
                    company.AppUser.FullName = CompanyName.Trim();
                    company.Industry = Industry?.Trim();
                    company.City = City?.Trim();
                    company.Country = Country?.Trim();
                    company.About = About?.Trim();
                    await _db.SaveChangesAsync();
                }

                return Json(new { success = true, message = "Step 1 updated successfully", imageUrl = profilePictureUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveStep1");
                return Json(new { success = false, errors = new[] { "An error occurred. Please try again." } });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveStep2(
            [FromForm] string CompanyLegalName,
            [FromForm] string StreetAddress,
            [FromForm] string PostalCode,
            [FromForm] string LegalCity,
            [FromForm] string LegalCountry,
            [FromForm] string LinkedInUrl,
            [FromForm] string WebsiteUrl,
            [FromForm] string VATNumber)
        {
            try
            {
                var userId2 = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var company2 = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId2);
                if (company2.Status != CompanyStatus.Approved)
                    return RedirectToAction("Meet", "Home");

                var userId = _userManager.GetUserId(User);
                var company = await _db.Companies.Include(x=>x.AppUser).FirstOrDefaultAsync(c => c.UserId == userId);
                if (company == null)
                    return Json(new { success = false, errors = new[] { "Please complete Step 1 first." } });

                company.CompanyLegalName = CompanyLegalName?.Trim();
                company.StreetAddress = StreetAddress?.Trim();
                company.PostalCode = PostalCode?.Trim();
                company.LegalCity = LegalCity?.Trim();
                company.LegalCountry = LegalCountry?.Trim();
                company.LinkedInUrl = LinkedInUrl?.Trim();
                company.WebsiteUrl = WebsiteUrl?.Trim();
                company.VATNumber = VATNumber?.Trim();
                company.AppUser.IsProfileCompleted = true; 
                await _db.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Company profile completed! Please wait for admin approval.",
                    redirectUrl = Url.Action("ProfileCompleted")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveStep2");
                return Json(new { success = false, errors = new[] { "An error occurred. Please try again." } });
            }
        }



        public async Task<IActionResult> MyAgents(int page = 1, int pageSize = 10)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            var countRequest = await _db.CompanyRequests
              .Where(a => a.CompanyId == company.UserId)
              .CountAsync();

            var allData = await _companyService.GetAllMyAgents(userId);
            if (allData == null)
                return NotFound();
            var totalCount = allData.Count;

            var pagedAgents = allData
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.CountRequest = countRequest;

            return View(pagedAgents);
        }

        public async Task<IActionResult> MyAgentDetails(string id)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            if (id == null)
                return NotFound("User Not Exist!");
            var data = await _agentService.GetAgentDetailsAsync(id);
            return View(data);
        }


        // Shifts
        public async Task<IActionResult> Shifts(int page = 1, int pageSize = 10)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            var data = await _db.Shifts
                .Where(x => x.CompanyId == userId)
                .OrderByDescending(x => x.ShiftDate)
                .ToListAsync();

            var totalCount = data.Count;

            var pagedAgents = data
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(pagedAgents);
        }


        // Hiring Requests
        public async Task<IActionResult> HiringRequests()
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            var model = new CompanyRequestDto
            {
                Requests = await _companyService.GetRequestsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HiringRequests(CompanyRequestDto model)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");
            if (!ModelState.IsValid)
            {
                // لو في خطأ رجع مع نفس الريكويستس
                model.Requests = await _companyService.GetRequestsAsync();
                return View(model);
            }

            await _companyService.AddRequestAsync(model.NewRequest);
            return RedirectToAction(nameof(HiringRequests));
        }
        [HttpPost]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company.Status != CompanyStatus.Approved)
                return RedirectToAction("Meet", "Home");

            var request = await _db.CompanyRequests.FindAsync(id);
            if (request == null) return NotFound();

            if (request.Status.ToString() == "Pending") // الحذف بس لو معلق
            {
                _db.CompanyRequests.Remove(request);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("HiringRequests");
        }


        public IActionResult ProfileCompleted()
        {
            return View();
        }
    }
}
