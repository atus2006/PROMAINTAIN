using System.Collections.Generic;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public interface IMaintenanceService
    {
        IEnumerable<MaintenanceSchedule> GetSchedules();
        IEnumerable<MaintenanceTask> GetTasks(int? technicianId);
        MaintenanceTask GetTask(int id);
        void SaveSchedule(MaintenanceSchedule schedule, string checklistItems);
        void GenerateDueTasks();
        void SubmitTask(MaintenanceTask task, IDictionary<int, bool> checklistValues, IDictionary<int, string> comments);
        DashboardSummary GetDashboardSummary();
        IEnumerable<Notification> GetNotifications();
    }
}
