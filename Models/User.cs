using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProMaintain.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public string Department { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<MaintenanceSchedule> AssignedSchedules { get; set; }
        public ICollection<MaintenanceTask> AssignedTasks { get; set; }
    }
}
