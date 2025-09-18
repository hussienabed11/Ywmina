using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Agent")]
    public class AgentProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IAgentService _agentService;
        private readonly IWebHostEnvironment _env;

        public AgentProfileController(UserManager<AppUser> userManager, IAgentService agentService, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _agentService = agentService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _agentService.GetProfileAsync(userId);

            ViewBag.FullName = profile?.AppUser?.FullName ?? "";
            ViewBag.Email = profile?.AppUser?.Email ?? "";
            ViewBag.ProfilePictureUrl = profile?.AppUser?.ProfilePictureUrl ?? "";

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
                    InstitutionUrl = profile.InstitutionURL ?? "",
                    EndDate = profile.EndDate?.ToString("yyyy-MM-dd") ?? "",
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

        // ===== STEP 1 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep1([FromBody] PersonalInfoDto dto)
        {
            if (dto == null)
            {
                return Json(new { success = false, errors = new[] { "Invalid data format." } });
            }

            if (string.IsNullOrEmpty(dto.DateOfBirth.ToString()) || dto.DateOfBirth == default(DateTime))
            {
                ModelState.AddModelError("DateOfBirth", "Date of Birth is required.");
            }
            if (string.IsNullOrEmpty(dto.EndDate.ToString()) || dto.EndDate == default(DateTime))
            {
                ModelState.AddModelError("EndDate", "End Date is required.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToArray();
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
                return Json(new { success = false, errors = new[] { "Server error: " + ex.Message } });
            }
        }
        // ===== STEP 2 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep2()
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                var form = Request.Form;
                var dto = new ProfessionalInfoDto
                {
                    CurrentJobTitle = form["CurrentJobTitle"],
                    YearsOfExperience = int.Parse(form["YearsOfExperience"]),
                    Skills = form["Skills"],
                    Language = form["Language"]
                };

                IFormFile? voiceFile = null;

                // Check if file uploaded normally
                if (Request.Form.Files.Count > 0)
                {
                    voiceFile = Request.Form.Files[0];
                }
                // Or if base64 audio sent
                else if (!string.IsNullOrEmpty(form["VoiceFileBase64"]))
                {
                    var base64 = form["VoiceFileBase64"];
                    var bytes = Convert.FromBase64String(base64);
                    voiceFile = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "VoiceFile", "recording.wav")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "audio/wav"
                    };
                }

                if (string.IsNullOrWhiteSpace(dto.CurrentJobTitle) ||
                    string.IsNullOrWhiteSpace(dto.Skills) ||
                    string.IsNullOrWhiteSpace(dto.Language))
                {
                    return Json(new { success = false, errors = new[] { "Please fill all required fields." } });
                }

                await _agentService.UpdateProfessionalInfoAsync(userId, dto, voiceFile);

                return Json(new { success = true, message = "Step 2 saved" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new[] { "An error occurred: " + ex.Message } });
            }
        }
        // ===== STEP 3 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep3([FromForm] AdditionalInfoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            var userId = _userManager.GetUserId(User);
            IFormFile? cvFile = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

            await _agentService.UpdateAdditionalInfoAsync(userId, dto, cvFile);

            // نظف أي بيانات مؤقتة
            return Json(new { success = true, message = "Profile completed!", redirectUrl = Url.Action("ProfileCompleted") });
        }

        public IActionResult ProfileCompleted()
        {
            return View();
        }
    }
}
