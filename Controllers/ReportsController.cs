using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;

namespace ProMaintain.Controllers
{
    [Authorize(Roles = "Admin,Viewer")]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Csv(string type)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Asset,Technician,Status,Due Date,Completed At");

            var rows = type == "overdue"
                ? _reportService.OverdueMaintenanceReport()
                : type == "asset-history"
                    ? _reportService.AssetWiseHistory()
                    : _reportService.MonthlyMaintenanceReport();

            foreach (var row in rows)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    row.Asset?.Name ?? string.Empty,
                    row.Technician?.Name ?? "Unassigned",
                    row.Status.ToString(),
                    row.DueDate.ToString("yyyy-MM-dd"),
                    row.CompletedAt.HasValue ? row.CompletedAt.Value.ToString("yyyy-MM-dd") : string.Empty
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", type + ".csv");
        }
    }
}
