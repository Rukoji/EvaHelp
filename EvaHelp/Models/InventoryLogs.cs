namespace EvaHelp.Models
{
    public class InventoryLogs
    {
        public int Id { get; set; }
        public int FoodItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // "Edit" or "Delete"
        public string Changes { get; set; } = string.Empty; // Optional summary of changed fields
        public string PerformedBy { get; set; } = string.Empty; // Email or UserId
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    }
}

