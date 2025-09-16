using Microsoft.AspNetCore.Mvc;

namespace Ywmina.App.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> RegisterAgent()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> RegisterCompany()
        {
            return View();
        }
    }
}
