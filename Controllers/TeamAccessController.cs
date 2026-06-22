using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;
using ProMaintain.Models;

namespace ProMaintain.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TeamAccessController : Controller
    {
        private readonly IUserService _userService;

        public TeamAccessController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View(_userService.GetUsers());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", _userService.GetUsers());
            }

            _userService.Save(user);
            return RedirectToAction("Index");
        }
    }
}
