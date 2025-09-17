using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Enum;
using Ywmina.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ywmina.App.Controllers
{   
    [Authorize(Roles = "Admin")]
    [Route("admin/agents")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IAgentService _agentService;

        public AdminController(AppDbContext db, IAgentService agentService)
        {
            _db = db;
            _agentService = agentService;
        }

        [HttpGet]
        public IActionResult All() => Ok(_db.AgentProfiles.Include(a => a.AppUser).ToList());

        //[HttpPost("{userId}/status")]
        //public async Task<IActionResult> SetStatus(string userId, [FromQuery] AgentStatus status)
        //{
        //    await _agentService.SetStatusAsync(userId, status);
        //    return Ok(new { message = "Status updated" });
        //}
    }

}
