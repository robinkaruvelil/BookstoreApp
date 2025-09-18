using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BookstoreApp.Controllers
{
    public class HomeController : Controller
    {
        // Default Home page
        public IActionResult Index()
        {
            // If the user is logged in, send them directly to Books list
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Books");
            }

            // Otherwise show the welcome page
            return View();
        }

        // Example About page (optional)
        [AllowAnonymous]
        public IActionResult About()
        {
            ViewData["Message"] = "Welcome to bookstore application.";
            return View();
        }

        // Example Privacy page (optional)
        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
