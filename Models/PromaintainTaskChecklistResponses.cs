using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainTaskChecklistResponses
    {
        public decimal Id { get; set; }
        public decimal MaintenanceTaskId { get; set; }
        public decimal ChecklistItemId { get; set; }
        public bool IsChecked { get; set; }
        public string Comments { get; set; }
    }
}
