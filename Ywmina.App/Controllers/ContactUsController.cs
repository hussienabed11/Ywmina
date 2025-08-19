using Microsoft.AspNetCore.Mvc;
using Ywmina.Core.Interface;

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
    }
}
