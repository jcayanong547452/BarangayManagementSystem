using Microsoft.AspNetCore.Mvc;

namespace BarangaySystem.Controllers
{
    public class IssuanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}