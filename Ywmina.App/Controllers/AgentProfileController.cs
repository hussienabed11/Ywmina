using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;


namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Agent")]
    [Route("agent/profile")]
    public class ProfileController : Controller
    {
        private readonly IAgentService _agentService;
        private readonly UserManager<AppUser> _userManager;

        public ProfileController(IAgentService agentService, UserManager<AppUser> userManager)
        {
            _agentService = agentService;
            _userManager = userManager;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _agentService.GetProfileAsync(userId);
            if (profile == null) return NotFound();
            return Ok(profile);
        }

        [HttpPost("step1")]
        public async Task<IActionResult> Step1([FromBody] PersonalInfoDto dto)
        {
            var userId = _userManager.GetUserId(User);
            await _agentService.UpdatePersonalInfoAsync(userId, dto);
            return Ok(new { message = "Step 1 saved" });
        }

        [HttpPost("step2")]
        public async Task<IActionResult> Step2([FromForm] ProfessionalInfoDto dto, IFormFile? voiceFile)
        {
            var userId = _userManager.GetUserId(User);
            await _agentService.UpdateProfessionalInfoAsync(userId, dto, voiceFile);
            return Ok(new { message = "Step 2 saved" });
        }

        [HttpPost("step3")]
        public async Task<IActionResult> Step3([FromForm] AdditionalInfoDto dto, IFormFile? cvFile)
        {
            var userId = _userManager.GetUserId(User);
            await _agentService.UpdateAdditionalInfoAsync(userId, dto, cvFile);
            return Ok(new { message = "Step 3 saved" });
        }
    }

}
