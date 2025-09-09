using AniMarket_app.Data;
using Microsoft.AspNetCore.Mvc;

namespace AniMarket_app.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult RegistrationPage()
        {
            return View();
        }
    }
}
