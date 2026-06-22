using System.Collections.Generic;

namespace ProMaintain.Models
{
    public class DashboardSummary
    {
        public int TotalAssets { get; set; }
        public int TasksDueToday { get; set; }
        public int OverdueTasks { get; set; }
        public int CompletedThisMonth { get; set; }
        public int AssetsUnderMaintenance { get; set; }
        public int FaultyAssets { get; set; }
        public IDictionary<string, int> TaskStatusCounts { get; set; }
        public IDictionary<string, int> AssetCategoryCounts { get; set; }
        public IDictionary<string, int> OverdueByDepartment { get; set; }
    }
}
