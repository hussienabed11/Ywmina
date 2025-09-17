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

        public AgentProfileController(UserManager<AppUser> userManager, IAgentService agentService)
        {
            _userManager = userManager;
            _agentService = agentService;
        }

        // الصفحة الرئيسية (كل الخطوات في صفحة واحدة)
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _agentService.GetProfileAsync(userId);

            // نمرر بيانات موجودة لو في أي
            ViewBag.FullName = profile?.AppUser?.FullName ?? "";
            ViewBag.Email = profile?.AppUser?.Email ?? "";
            // ... إلخ

            return View();
        }

        // ===== STEP 1 AJAX =====
        [HttpPost]
        public async Task<IActionResult> SaveStep1([FromBody] PersonalInfoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            var userId = _userManager.GetUserId(User);
            await _agentService.UpdatePersonalInfoAsync(userId, dto);

            return Json(new { success = true, message = "Step 1 saved" });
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
