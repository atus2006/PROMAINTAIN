namespace ProMaintain.Models
{
    public enum UserRole
    {
        Admin,
        Technician,
        Viewer
    }

    public enum AssetStatus
    {
        Active,
        UnderMaintenance,
        Faulty,
        Retired
    }

    public enum MaintenanceFrequency
    {
        Weekly,
        Monthly,
        Quarterly,
        Custom
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public enum MaintenanceTaskStatus
    {
        Pending,
        Assigned,
        InProgress,
        Completed,
        Overdue,
        Skipped
    }
}
