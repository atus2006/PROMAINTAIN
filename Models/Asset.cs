using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProMaintain.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Asset ID")]
        public string AssetCode { get; set; }

        [Required]
        [Display(Name = "Asset name")]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        [Display(Name = "Serial number")]
        public string SerialNumber { get; set; }

        [Display(Name = "IP address")]
        public string IpAddress { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string Department { get; set; }

        [Display(Name = "Purchase date")]
        public DateTime PurchaseDate { get; set; }

        [Display(Name = "Warranty expiry")]
        public DateTime WarrantyExpiry { get; set; }

        public AssetStatus Status { get; set; }

        [Display(Name = "QR code")]
        public string QrCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; }
        public ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
    }
}
