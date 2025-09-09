using Microsoft.AspNetCore.Mvc;

namespace AniMarket_app.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult About()
        {
            return View();
        }
    }
}
