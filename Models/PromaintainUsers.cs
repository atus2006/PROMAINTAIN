using System;
using System.Collections.Generic;

namespace ProMaintain.Models
{
    public partial class PromaintainUsers
    {
        public decimal Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
