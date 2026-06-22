using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;
using ProMaintain.Models;

namespace ProMaintain.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;

        public HistoryController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        public IActionResult Index()
        {
            return View(_maintenanceService.GetTasks(null).Where(task => task.Status == MaintenanceTaskStatus.Completed));
        }
    }
}
