using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainNotifications
    {
        public decimal Id { get; set; }
        public decimal UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
