using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainMaintenanceSchedules
    {
        public decimal Id { get; set; }
        public decimal AssetId { get; set; }
        public string Title { get; set; }
        public string MaintenanceType { get; set; }
        public string Frequency { get; set; }
        public decimal? IntervalDays { get; set; }
        public decimal AssignedTo { get; set; }
        public string Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime NextDueDate { get; set; }
        public string Instructions { get; set; }
        public bool IsActive { get; set; }
    }
}
