using Microsoft.AspNetCore.Mvc;

namespace MVC_Business.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
