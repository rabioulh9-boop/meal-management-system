namespace meal_management.Models
{
    public class RecentTransactionViewModel
    {
        public decimal Amount { get; set; }

        public string MealType { get; set; } = "";

        public DateTime Date { get; set; }
    }
}