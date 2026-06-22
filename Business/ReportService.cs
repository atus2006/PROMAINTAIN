using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProMaintain.Data;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public class ReportService : IReportService
    {
        private readonly ProMaintainDbContext _dbContext;

        public ReportService(ProMaintainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<MaintenanceTask> MonthlyMaintenanceReport()
        {
            return QueryTasks()
                .Where(task => task.DueDate.Month == DateTime.Today.Month && task.DueDate.Year == DateTime.Today.Year)
                .ToList();
        }

        public IEnumerable<MaintenanceTask> AssetWiseHistory()
        {
            return QueryTasks().OrderBy(task => task.Asset.Name).ThenByDescending(task => task.DueDate).ToList();
        }

        public IEnumerable<MaintenanceTask> OverdueMaintenanceReport()
        {
            return QueryTasks().ToList().Where(task => task.Status == MaintenanceTaskStatus.Overdue);
        }

        public IEnumerable<Asset> WarrantyExpiryReport()
        {
            return _dbContext.Assets.OrderBy(asset => asset.WarrantyExpiry).ToList();
        }

        private IQueryable<MaintenanceTask> QueryTasks()
        {
            return _dbContext.MaintenanceTasks
                .Include(task => task.Asset)
                .Include(task => task.Technician);
        }
    }
}
