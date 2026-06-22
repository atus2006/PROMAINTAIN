using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProMaintain.Data;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly ProMaintainDbContext _dbContext;

        public MaintenanceService(ProMaintainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<MaintenanceSchedule> GetSchedules()
        {
            return _dbContext.MaintenanceSchedules
                .Include(schedule => schedule.Asset)
                .Include(schedule => schedule.Technician)
                .Include(schedule => schedule.ChecklistItems)
                .OrderBy(schedule => schedule.NextDueDate)
                .ToList();
        }

        public IEnumerable<MaintenanceTask> GetTasks(int? technicianId)
        {
            GenerateDueTasks();
            var tasks = _dbContext.MaintenanceTasks
                .Include(task => task.Asset)
                .Include(task => task.Technician)
                .Include(task => task.MaintenanceSchedule)
                    .ThenInclude(schedule => schedule.ChecklistItems)
                .AsQueryable();

            if (technicianId.HasValue)
            {
                tasks = tasks.Where(task => task.AssignedTo == technicianId.Value);
            }

            return tasks.OrderBy(task => task.DueDate).ToList();
        }

        public MaintenanceTask GetTask(int id)
        {
            return _dbContext.MaintenanceTasks
                .Include(task => task.Asset)
                .Include(task => task.Technician)
                .Include(task => task.MaintenanceSchedule)
                    .ThenInclude(schedule => schedule.ChecklistItems)
                .Include(task => task.ChecklistResponses)
                .FirstOrDefault(task => task.Id == id);
        }

        public void SaveSchedule(MaintenanceSchedule schedule, string checklistItems)
        {
            schedule.Id = NextScheduleId();
            schedule.IsActive = true;
            schedule.ChecklistItems = ParseChecklist(checklistItems);

            var nextChecklistItemId = NextChecklistItemId();
            foreach (var item in schedule.ChecklistItems)
            {
                item.Id = nextChecklistItemId++;
                item.MaintenanceScheduleId = schedule.Id;
            }

            _dbContext.MaintenanceSchedules.Add(schedule);
            _dbContext.SaveChanges();
        }

        public void GenerateDueTasks()
        {
            var upcomingDate = DateTime.Today.AddDays(3);
            var schedules = _dbContext.MaintenanceSchedules
                .Where(schedule => schedule.IsActive && schedule.NextDueDate <= upcomingDate)
                .ToList();

            var nextTaskId = NextTaskId();
            foreach (var schedule in schedules)
            {
                var exists = _dbContext.MaintenanceTasks.Any(task =>
                    task.MaintenanceScheduleId == schedule.Id &&
                    task.DueDate.Date == schedule.NextDueDate.Date);

                if (!exists)
                {
                    _dbContext.MaintenanceTasks.Add(new MaintenanceTask
                    {
                        Id = nextTaskId++,
                        MaintenanceScheduleId = schedule.Id,
                        AssetId = schedule.AssetId,
                        AssignedTo = schedule.AssignedTo,
                        DueDate = schedule.NextDueDate,
                        Status = MaintenanceTaskStatus.Assigned,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            var overdueTasks = _dbContext.MaintenanceTasks
                .Where(task => task.DueDate < DateTime.Today)
                .ToList()
                .Where(task =>
                    task.Status == MaintenanceTaskStatus.Pending ||
                    task.Status == MaintenanceTaskStatus.Assigned ||
                    task.Status == MaintenanceTaskStatus.InProgress);

            foreach (var task in overdueTasks)
            {
                task.Status = MaintenanceTaskStatus.Overdue;
            }

            _dbContext.SaveChanges();
        }

        public void SubmitTask(MaintenanceTask submittedTask, IDictionary<int, bool> checklistValues, IDictionary<int, string> comments)
        {
            var task = _dbContext.MaintenanceTasks
                .Include(item => item.MaintenanceSchedule)
                .FirstOrDefault(item => item.Id == submittedTask.Id);

            if (task == null)
            {
                return;
            }

            task.Status = submittedTask.Status;
            task.Remarks = submittedTask.Remarks;

            if (task.Status == MaintenanceTaskStatus.InProgress && !task.StartedAt.HasValue)
            {
                task.StartedAt = DateTime.Now;
            }

            if (task.Status == MaintenanceTaskStatus.Completed)
            {
                task.CompletedAt = DateTime.Now;
                task.MaintenanceSchedule.NextDueDate = CalculateNextDueDate(task.DueDate, task.MaintenanceSchedule);
            }

            if (!string.IsNullOrWhiteSpace(submittedTask.UploadedDocumentPath))
            {
                task.UploadedDocumentPath = submittedTask.UploadedDocumentPath;
            }

            var oldResponses = _dbContext.TaskChecklistResponses.Where(response => response.MaintenanceTaskId == task.Id);
            _dbContext.TaskChecklistResponses.RemoveRange(oldResponses);

            var nextResponseId = NextChecklistResponseId();
            foreach (var item in checklistValues)
            {
                _dbContext.TaskChecklistResponses.Add(new TaskChecklistResponse
                {
                    Id = nextResponseId++,
                    MaintenanceTaskId = task.Id,
                    ChecklistItemId = item.Key,
                    IsChecked = item.Value,
                    Comment = comments.ContainsKey(item.Key) ? comments[item.Key] : null
                });
            }

            _dbContext.SaveChanges();
        }

        public DashboardSummary GetDashboardSummary()
        {
            GenerateDueTasks();
            var tasks = _dbContext.MaintenanceTasks.Include(task => task.Asset).ToList();
            var assets = _dbContext.Assets.ToList();

            return new DashboardSummary
            {
                TotalAssets = assets.Count,
                TasksDueToday = tasks.Count(task => task.DueDate.Date == DateTime.Today && task.Status != MaintenanceTaskStatus.Completed),
                OverdueTasks = tasks.Count(task => task.Status == MaintenanceTaskStatus.Overdue),
                CompletedThisMonth = tasks.Count(task => task.Status == MaintenanceTaskStatus.Completed && task.CompletedAt.HasValue && task.CompletedAt.Value.Month == DateTime.Today.Month),
                AssetsUnderMaintenance = assets.Count(asset => asset.Status == AssetStatus.UnderMaintenance),
                FaultyAssets = assets.Count(asset => asset.Status == AssetStatus.Faulty),
                TaskStatusCounts = tasks.GroupBy(task => task.Status.ToString()).ToDictionary(group => group.Key, group => group.Count()),
                AssetCategoryCounts = assets.GroupBy(asset => asset.Category).ToDictionary(group => group.Key, group => group.Count()),
                OverdueByDepartment = tasks.Where(task => task.Status == MaintenanceTaskStatus.Overdue).GroupBy(task => task.Asset.Department).ToDictionary(group => group.Key, group => group.Count())
            };
        }

        public IEnumerable<Notification> GetNotifications()
        {
            var warrantyAssets = _dbContext.Assets
                .Where(asset => asset.WarrantyExpiry <= DateTime.Today.AddDays(30))
                .ToList()
                .Where(asset => asset.Status != AssetStatus.Retired)
                .Select(asset => new Notification
                {
                    Title = "Warranty expiring soon",
                    Message = asset.Name + " warranty expires on " + asset.WarrantyExpiry.ToString("dd MMM yyyy"),
                    Type = "Warranty",
                    CreatedAt = DateTime.Now
                });

            var taskAlerts = _dbContext.MaintenanceTasks
                .Include(task => task.Asset)
                .Where(task => task.DueDate <= DateTime.Today.AddDays(3))
                .ToList()
                .Where(task => task.Status == MaintenanceTaskStatus.Overdue || task.DueDate <= DateTime.Today.AddDays(3))
                .Select(task => new Notification
                {
                    Title = task.Status == MaintenanceTaskStatus.Overdue ? "Task overdue" : "Maintenance due",
                    Message = task.Asset.Name + " is due on " + task.DueDate.ToString("dd MMM yyyy"),
                    Type = task.Status.ToString(),
                    CreatedAt = DateTime.Now
                });

            return taskAlerts.Concat(warrantyAssets).ToList();
        }

        private static List<ChecklistItem> ParseChecklist(string checklistItems)
        {
            return (checklistItems ?? string.Empty)
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(text => new ChecklistItem { ItemText = text.Trim() })
                .ToList();
        }

        private static DateTime CalculateNextDueDate(DateTime date, MaintenanceSchedule schedule)
        {
            if (schedule.Frequency == MaintenanceFrequency.Weekly)
            {
                return date.AddDays(7);
            }

            if (schedule.Frequency == MaintenanceFrequency.Monthly)
            {
                return date.AddMonths(1);
            }

            if (schedule.Frequency == MaintenanceFrequency.Quarterly)
            {
                return date.AddMonths(3);
            }

            return date.AddDays(schedule.IntervalDays ?? 1);
        }

        private int NextScheduleId()
        {
            return (_dbContext.MaintenanceSchedules.Select(schedule => (int?)schedule.Id).Max() ?? 0) + 1;
        }

        private int NextTaskId()
        {
            return (_dbContext.MaintenanceTasks.Select(task => (int?)task.Id).Max() ?? 0) + 1;
        }

        private int NextChecklistItemId()
        {
            return (_dbContext.ChecklistItems.Select(item => (int?)item.Id).Max() ?? 0) + 1;
        }

        private int NextChecklistResponseId()
        {
            return (_dbContext.TaskChecklistResponses.Select(response => (int?)response.Id).Max() ?? 0) + 1;
        }
    }
}
