using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProMaintain.Business;
using ProMaintain.Models;

namespace ProMaintain.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MaintenanceController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;
        private readonly IAssetService _assetService;
        private readonly IUserService _userService;

        public MaintenanceController(IMaintenanceService maintenanceService, IAssetService assetService, IUserService userService)
        {
            _maintenanceService = maintenanceService;
            _assetService = assetService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View(_maintenanceService.GetSchedules());
        }

        public IActionResult Create()
        {
            LoadLists();
            return View(new MaintenanceSchedule
            {
                StartDate = System.DateTime.Today,
                NextDueDate = System.DateTime.Today.AddDays(7),
                Frequency = MaintenanceFrequency.Weekly,
                Priority = Priority.Medium
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MaintenanceSchedule schedule, string checklistItems)
        {
            if (!ModelState.IsValid)
            {
                LoadLists();
                ViewBag.ChecklistItems = checklistItems;
                return View(schedule);
            }

            _maintenanceService.SaveSchedule(schedule, checklistItems);
            return RedirectToAction("Index");
        }

        private void LoadLists()
        {
            ViewBag.Assets = new SelectList(_assetService.Search(null), "Id", "Name");
            ViewBag.Technicians = new SelectList(_userService.GetTechnicians(), "Id", "Name");
        }
    }
}
