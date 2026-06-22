using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;

namespace ProMaintain.Controllers
{
    [Authorize]
    public class AlertsController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;

        public AlertsController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        public IActionResult Index()
        {
            return View(_maintenanceService.GetNotifications());
        }
    }
}
