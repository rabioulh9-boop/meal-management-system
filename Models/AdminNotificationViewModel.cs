using System.ComponentModel.DataAnnotations;

namespace meal_management.Models
{
    public class AdminNotificationViewModel
    {
        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(120)]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Please enter a message.")]
        [StringLength(1000)]
        public string Message { get; set; } = "";

        public string NotificationType { get; set; } = "Announcement";

        public int? StudentId { get; set; }

        public List<AdminStudentOptionViewModel> Students { get; set; } = new();

        public List<NotificationViewModel> RecentNotifications { get; set; } = new();
    }

    public class AdminStudentOptionViewModel
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public string RoomNumber { get; set; } = "";
    }
}
