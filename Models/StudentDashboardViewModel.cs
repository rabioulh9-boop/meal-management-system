namespace meal_management.Models
{
    public class StudentDashboardViewModel
    {
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";

        public decimal WalletBalance { get; set; }

        public int MealsThisMonth { get; set; }

        public decimal TotalSpent { get; set; }

        public int TodayBooked { get; set; }

        public List<TodayMealViewModel> TodayMeals { get; set; }
            = new List<TodayMealViewModel>();

        public List<RecentTransactionViewModel> RecentTransactions { get; set; }
            = new List<RecentTransactionViewModel>();
    }
}