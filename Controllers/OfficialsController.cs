using Microsoft.AspNetCore.Mvc;

namespace BarangaySystem.Controllers
{
    public class OfficialsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
