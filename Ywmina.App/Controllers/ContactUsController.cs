using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS;

namespace Ywmina.App.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly IContactService _service;
        public ContactUsController(IContactService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index()
        {
           var allData = await _service.GetAllContacts();
            return View(allData);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ContactDTO dTO)
        {
            var allData = await _service.AddContact(dTO);
            return Json(new { success = true, message = allData });
        }
    }
}
