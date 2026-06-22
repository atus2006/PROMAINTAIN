using Microsoft.AspNetCore.Mvc;

namespace ProMaintain.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }
    }
}
