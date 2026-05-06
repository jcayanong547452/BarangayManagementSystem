using Microsoft.AspNetCore.Mvc;

namespace BarangaySystem.Controllers
{
    public class AnnouncementsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
