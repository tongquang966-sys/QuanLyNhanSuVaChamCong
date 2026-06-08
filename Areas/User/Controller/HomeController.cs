using Microsoft.AspNetCore.Mvc;

namespace WebApp.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // 🔥 QUAY VỀ HOME PUBLIC (KHÔNG AREA)
            return RedirectToAction(
                "Index",
                "Home",
                new { area = "" }
            );
        }
    }
}
