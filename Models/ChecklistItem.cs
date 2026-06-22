using System.ComponentModel.DataAnnotations;

namespace ProMaintain.Models
{
    public class ChecklistItem
    {
        public int Id { get; set; }

        public int MaintenanceScheduleId { get; set; }

        [Required]
        [Display(Name = "Checklist item")]
        public string ItemText { get; set; }

        public MaintenanceSchedule MaintenanceSchedule { get; set; }
    }
}
