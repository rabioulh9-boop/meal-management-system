namespace meal_management.Models
{
    public class AdminBookingsViewModel
    {
        public string SelectedMealType { get; set; } = "All";
        public DateTime SelectedDate { get; set; } = DateTime.Today;
        public List<AdminBookingRowViewModel> Bookings { get; set; } = new();
    }

    public class AdminBookingRowViewModel
    {
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public string MealType { get; set; } = "";
        public decimal Price { get; set; }
        public DateTime BookedAt { get; set; }
        public string Status { get; set; } = "";
    }
}
