using Microsoft.AspNetCore.Mvc;

namespace ComplaintTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Dashboard", "Admin");
                return RedirectToAction("Index", "Complaint");
            }
            return View();
        }

        public IActionResult Privacy() => View();
        public IActionResult AccessDenied() => View();
    }
}
