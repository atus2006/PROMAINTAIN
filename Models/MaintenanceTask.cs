using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProMaintain.Models
{
    public class MaintenanceTask
    {
        public int Id { get; set; }

        public int MaintenanceScheduleId { get; set; }

        public int AssetId { get; set; }

        [Display(Name = "Assigned technician")]
        public int AssignedTo { get; set; }

        [Display(Name = "Due date")]
        public DateTime DueDate { get; set; }

        public MaintenanceTaskStatus Status { get; set; }

        [Display(Name = "Started at")]
        public DateTime? StartedAt { get; set; }

        [Display(Name = "Completed at")]
        public DateTime? CompletedAt { get; set; }

        public string Remarks { get; set; }

        public string UploadedDocumentPath { get; set; }

        public DateTime CreatedAt { get; set; }

        public MaintenanceSchedule MaintenanceSchedule { get; set; }
        public Asset Asset { get; set; }
        public User Technician { get; set; }
        public ICollection<TaskChecklistResponse> ChecklistResponses { get; set; }
    }
}
