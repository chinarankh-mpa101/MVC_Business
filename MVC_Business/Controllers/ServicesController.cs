using Microsoft.AspNetCore.Mvc;

namespace MVC_Business.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
