using Microsoft.AspNetCore.Mvc;

namespace NCC.Controllers
{
    public class AboutUsController : Controller
    {
        // This looks for Views/AboutUs/AboutUs.cshtml
        public IActionResult AboutUs()
        {
            return View();
        }
    }
}