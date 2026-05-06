using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    public IActionResult Login()
    {
        ViewBag.Mode = "Resident";
        return View();
    }

    public IActionResult AdminLogin()
    {
        ViewBag.Mode = "Admin";
        return View("Login");
    }
}