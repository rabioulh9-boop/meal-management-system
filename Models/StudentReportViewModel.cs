namespace meal_management.Models
{
    public class StudentReportViewModel
    {
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal WalletBalance { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalRecharged { get; set; }
        public List<RecentBookingViewModel> Bookings { get; set; } = new();
        public List<WalletTransactionViewModel> Transactions { get; set; } = new();
    }
}
