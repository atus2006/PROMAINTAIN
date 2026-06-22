using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;
using ProMaintain.Models;

namespace ProMaintain.Controllers
{
    [Authorize(Roles = "Admin,Technician")]
    public class ActionItemsController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;
        private readonly IHostingEnvironment _hostingEnvironment;

        public ActionItemsController(IMaintenanceService maintenanceService, IHostingEnvironment hostingEnvironment)
        {
            _maintenanceService = maintenanceService;
            _hostingEnvironment = hostingEnvironment;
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

            return View(_maintenanceService.GetTasks(technicianId));
        }

        public IActionResult Details(int id)
        {
            var task = _maintenanceService.GetTask(id);
            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(int id, MaintenanceTaskStatus status, string remarks, IFormFile uploadedDocument)
        {
            var task = _maintenanceService.GetTask(id);
            if (task == null)
            {
                return NotFound();
            }

            var checklistValues = new Dictionary<int, bool>();
            var comments = new Dictionary<int, string>();

            foreach (var item in task.MaintenanceSchedule.ChecklistItems)
            {
                checklistValues[item.Id] = Request.Form["check_" + item.Id] == "on";
                comments[item.Id] = Request.Form["comment_" + item.Id];
            }

            var submitted = new MaintenanceTask { Id = id, Status = status, Remarks = remarks };
            if (uploadedDocument != null && uploadedDocument.Length > 0)
            {
                var uploadDirectory = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDirectory);
                var fileName = id + "_" + Path.GetFileName(uploadedDocument.FileName);
                using (var stream = new FileStream(Path.Combine(uploadDirectory, fileName), FileMode.Create))
                {
                    uploadedDocument.CopyTo(stream);
                }

                submitted.UploadedDocumentPath = "/uploads/" + fileName;
            }

            _maintenanceService.SubmitTask(submitted, checklistValues, comments);
            return RedirectToAction("Index");
        }
    }
}
