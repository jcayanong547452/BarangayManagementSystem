using Microsoft.AspNetCore.Mvc;

namespace BarangaySystem.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
