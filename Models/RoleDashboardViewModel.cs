using System.Collections.Generic;

namespace ProMaintain.Models
{
    public class RoleDashboardViewModel
    {
        public DashboardSummary Summary { get; set; }
        public IEnumerable<Asset> Assets { get; set; }
        public IEnumerable<MaintenanceTask> Tasks { get; set; }
        public IEnumerable<MaintenanceSchedule> Schedules { get; set; }
        public IEnumerable<Notification> Notifications { get; set; }
        public IEnumerable<User> Users { get; set; }
    }
}
