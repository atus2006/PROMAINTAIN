namespace ProMaintain.Models
{
    public class TaskChecklistResponse
    {
        public int Id { get; set; }
        public int MaintenanceTaskId { get; set; }
        public int ChecklistItemId { get; set; }
        public bool IsChecked { get; set; }
        public string Comment { get; set; }
        public MaintenanceTask MaintenanceTask { get; set; }
        public ChecklistItem ChecklistItem { get; set; }
    }
}
