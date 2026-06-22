using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProMaintain.Models
{
    public class MaintenanceSchedule
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Asset")]
        public int AssetId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Maintenance type")]
        public string MaintenanceType { get; set; }

        public MaintenanceFrequency Frequency { get; set; }

        [Display(Name = "Custom interval days")]
        public int? IntervalDays { get; set; }

        [Display(Name = "Assigned technician")]
        public int AssignedTo { get; set; }

        public Priority Priority { get; set; }

        [Display(Name = "Start date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "Next due date")]
        public DateTime NextDueDate { get; set; }

        public string Instructions { get; set; }

        public bool IsActive { get; set; }

        public Asset Asset { get; set; }
        public User Technician { get; set; }
        public ICollection<ChecklistItem> ChecklistItems { get; set; }
        public ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
    }
}
