using Microsoft.AspNetCore.Mvc;

namespace Duc1.Controllers
{
    public class Duc1Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();

        }
    }
}
