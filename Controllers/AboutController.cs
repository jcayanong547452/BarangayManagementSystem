using Microsoft.AspNetCore.Mvc;

namespace BarangaySystem.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
