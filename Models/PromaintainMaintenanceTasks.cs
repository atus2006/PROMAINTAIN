using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainMaintenanceTasks
    {
        public decimal Id { get; set; }
        public decimal MaintenanceScheduleId { get; set; }
        public decimal AssetId { get; set; }
        public decimal AssignedTo { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Remarks { get; set; }
        public string UploadedDocumentPath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
