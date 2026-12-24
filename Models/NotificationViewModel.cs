namespace meal_management.Models
{
    public class NotificationViewModel
    {
        public int NotificationId { get; set; }
        public int? StudentId { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public string NotificationType { get; set; } = "";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
