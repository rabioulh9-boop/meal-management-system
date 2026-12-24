namespace meal_management.Models
{
    public class WalletViewModel
    {
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";

        public decimal Balance { get; set; }

        public decimal TotalRecharged { get; set; }

        public decimal TotalSpent { get; set; }

        public int TransactionCount { get; set; }

        public List<WalletTransactionViewModel> Transactions { get; set; }
            = new List<WalletTransactionViewModel>();
        public List<RecentBookingViewModel> RecentBookings { get; set; }
            = new List<RecentBookingViewModel>();

        public List<WalletRechargeRequestViewModel> RechargeRequests { get; set; }
            = new List<WalletRechargeRequestViewModel>();
    }


    public class WalletTransactionViewModel
    {
        public decimal Amount { get; set; }

        public string TransactionType { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime Date { get; set; }

        public decimal BalanceAfter { get; set; }

        public bool IsCredit { get; set; }
    }
}