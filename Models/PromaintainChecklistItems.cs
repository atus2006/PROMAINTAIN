using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainChecklistItems
    {
        public decimal Id { get; set; }
        public decimal MaintenanceScheduleId { get; set; }
        public string ItemText { get; set; }
    }
}
