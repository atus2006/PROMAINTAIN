using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;
using ProMaintain.Models;
using System.Security.Claims;

namespace ProMaintain.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;
        private readonly IAssetService _assetService;
        private readonly IUserService _userService;

        public DashboardController(IMaintenanceService maintenanceService, IAssetService assetService, IUserService userService)
        {
            _maintenanceService = maintenanceService;
            _assetService = assetService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            int? technicianId = null;
            if (User.IsInRole("Technician"))
            {
                int parsedTechnicianId;
                if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out parsedTechnicianId))
                {
                    return RedirectToAction("Logout", "Account");
                }

                technicianId = parsedTechnicianId;
            }

            var model = new RoleDashboardViewModel
            {
                Summary = _maintenanceService.GetDashboardSummary(),
                Assets = _assetService.Search(null),
                Tasks = _maintenanceService.GetTasks(technicianId),
                Schedules = _maintenanceService.GetSchedules(),
                Notifications = _maintenanceService.GetNotifications(),
                Users = _userService.GetUsers()
            };

            if (User.IsInRole("Admin"))
            {
                return View("Admin", model);
            }

            if (User.IsInRole("Technician"))
            {
                return View("Technician", model);
            }

            return View("Viewer", model);
        }
    }
}
