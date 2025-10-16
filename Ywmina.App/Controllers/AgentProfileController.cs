using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Agent")]
    public class AgentProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IAgentService _agentService;
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _db;

        public AgentProfileController(UserManager<AppUser> userManager, IAgentService agentService, IWebHostEnvironment env, AppDbContext db)
        {
            _userManager = userManager;
            _agentService = agentService;
            _env = env;
            _db = db;
        }


        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _agentService.GetProfileAsync(userId);
            var user = await _userManager.FindByIdAsync(userId);

            // 🟢 Step 1
            ViewBag.FullName = profile?.AppUser?.FullName ?? "";
            ViewBag.Email = profile?.AppUser?.Email ?? "";
            ViewBag.Phone = profile?.PhoneNumber ?? "";
            ViewBag.DateOfBirth = profile?.DateOfBirth?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.Nationality = profile?.Nationality ?? "";
            ViewBag.Status = profile?.Status.ToString() ?? "";
         
            ViewBag.Address = profile?.Address ?? "";
            ViewBag.EducationLevel = profile?.LevelOfEducation ?? "";
            ViewBag.FieldOfStudy = profile?.FieldOfStudy ?? "";
            ViewBag.Institution = profile?.Institution ?? "";
           // ViewBag.InstitutionUrl = profile?.InstitutionURL ?? "";
            ViewBag.EndDate = profile?.EndYears;
            ViewBag.ProfilePictureUrl = user?.ProfilePictureUrl ?? "";

            // 🟢 Step 2
            ViewBag.CurrentJobTitle = profile?.CurrentJobTitle ?? "";
            ViewBag.YearsOfExperience = profile?.YearsOfExperience ?? 0;
            ViewBag.SkillsStep2 = profile?.Skills ?? "";
            ViewBag.Languages = profile.Languages?.Split(',').ToList() ?? new List<string>();
          
            ViewBag.VoiceRecords = profile?.VoiceRecord ?? ""; 

            // 🟢 Step 3
            ViewBag.EmploymentType = profile?.EmploymentType ?? "Full-Time";
            ViewBag.ExpectedSalary = profile?.ExpectedSalary ?? 0m;
            ViewBag.CoverLetter = profile?.NotesCoverLetter ?? "";
            ViewBag.SkillsStep3 = profile?.Skills ?? "";
            ViewBag.LinkedIn = profile?.LinkedInProfile ?? "";
            ViewBag.CvFileUrl = profile?.CvFilePath ?? "";
            ViewBag.IsProfileCompleted = profile?.AppUser.IsProfileCompleted;


            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetProfileData()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var profile = await _agentService.GetProfileAsync(userId);
                var user = await _userManager.FindByIdAsync(userId);

                if (profile == null)
                {
                    return Json(new { success = false, message = "Profile not found" });
                }

                var step1Data = new
                {
                    FullName = profile.AppUser?.FullName ?? "",
                    Email = profile.AppUser?.Email ?? "",
                    Phone = profile.PhoneNumber ?? "",
                    DateOfBirth = profile.DateOfBirth?.ToString("yyyy-MM-dd") ?? "",
                    Nationality = profile.Nationality ?? "",
                    //Country = profile.Country ?? "",
                    //City = profile.City ?? "",
                    Address = profile.Address ?? "",
                    EducationLevel = profile.LevelOfEducation ?? "",
                    FieldOfStudy = profile.FieldOfStudy ?? "",
                    Institution = profile.Institution ?? "",
                   // InstitutionUrl = profile.InstitutionURL ?? "",
                    EndDate = profile.EndYears,
                    ProfilePictureUrl = user?.ProfilePictureUrl
                };

                var step2Data = new
                {
                    CurrentJobTitle = profile.CurrentJobTitle ?? "",
                    YearsOfExperience = profile.YearsOfExperience ?? 0,
                    Skills = profile.Skills ?? "",
                    Language = profile.Languages ?? "",
                    VoiceFileUrl = profile.VoiceRecord
                };

                var step3Data = new
                {
                    EmploymentType = profile.EmploymentType ?? "Full-Time",
                    ExpectedSalary = profile.ExpectedSalary ?? 0m,
                    CoverLetter = profile.NotesCoverLetter ?? "",
                    Skills = profile.Skills ?? "",
                    CvFileUrl = profile.CvFilePath
                };

                return Json(new
                {
                    success = true,
                    step1 = step1Data,
                    step2 = step2Data,
                    step3 = step3Data
                });
            }
            catch (Exception ex)
            {
                // 👇 مهم: نرجع JSON حتى لو حصل Exception
                return Json(new { success = false, message = "Error loading profile: " + ex.Message });
            }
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
        public async Task<IActionResult> SaveStep1([FromBody] PersonalInfoDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return Json(new { success = false, errors });
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                await _agentService.UpdatePersonalInfoAsync(userId, dto);
                return Json(new { success = true, message = "Step 1 saved" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new { General = new[] { "Server error: " + ex.Message } } });
            }
        }

        // ===== STEP 2 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep2([FromForm] ProfessionalInfoDto dto)
        {
            if (dto == null)
            {
                return Json(new { success = false, errors = new[] { "Invalid data format." } });
            }

            if (string.IsNullOrWhiteSpace(dto.CurrentJobTitle) ||
                string.IsNullOrWhiteSpace(dto.Skills) ||
                dto.Language == null || !dto.Language.Any())
            {
                return Json(new { success = false, errors = new[] { "Please fill all required fields." } });
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                IFormFile? voiceFile = null;

                if (!string.IsNullOrEmpty(dto.VoiceFileBase64))
                {
                    var bytes = Convert.FromBase64String(dto.VoiceFileBase64);
                    voiceFile = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "VoiceFile", $"recording_{dto.SelectedLanguage}.wav")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "audio/wav"
                    };
                }

                await _agentService.UpdateProfessionalInfoAsync(userId, dto, voiceFile);
                return Json(new { success = true, message = "Step 2 saved" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new[] { "Server error: " + ex.Message } });
            }
        }

        // ===== STEP 3 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep3([FromForm] AdditionalInfoDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return Json(new { success = false, errors });
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                IFormFile? cvFile = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                await _agentService.UpdateAdditionalInfoAsync(userId, dto, cvFile);

                return Json(new { success = true, message = "Profile completed!", redirectUrl = Url.Action("ProfileCompleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new { General = new[] { "Server error: " + ex.Message } } });
            }
        }

        public IActionResult ProfileCompleted()
        {
            return View();
        }
    }
}
