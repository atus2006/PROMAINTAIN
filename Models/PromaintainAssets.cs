using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainAssets
    {
        public decimal Id { get; set; }
        public string AssetCode { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string SerialNumber { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        public string Status { get; set; }
        public string QrCode { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
