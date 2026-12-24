namespace meal_management.Models
{
    public class AdminDashboardViewModel
    {
        public int ActiveStudents { get; set; }
        public int TodayMeals { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal TotalDue { get; set; }
        public int LowBalanceCount { get; set; }
        public decimal SixMonthRevenue { get; set; }
        public List<MonthlyRevenueViewModel> MonthlyRevenueData { get; set; } = new();
        public List<MealSessionViewModel> TodaySessions { get; set; } = new();
        public List<RecentMealActivityViewModel> RecentActivities { get; set; } = new();
        public List<LowBalanceAlertViewModel> LowBalanceAlerts { get; set; } = new();
    }

    public class MonthlyRevenueViewModel
    {
        public string Month { get; set; } = "";
        public decimal Revenue { get; set; }
    }

    public class MealSessionViewModel
    {
        public string MealType { get; set; } = "";
        public string Time { get; set; } = "";
        public string Icon { get; set; } = "";
        public int BookedCount { get; set; }
        public int TotalStudents { get; set; }
        public decimal Collected { get; set; }
    }

    public class RecentMealActivityViewModel
    {
        public string Initials { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string MealType { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = "";
    }

    public class LowBalanceAlertViewModel
    {
        public string Initials { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal Balance { get; set; }
    }
}
