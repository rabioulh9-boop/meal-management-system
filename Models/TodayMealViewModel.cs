namespace meal_management.Models
{
    public class TodayMealViewModel
    {
        public int MealRateId { get; set; }

        public string MealType { get; set; } = "";

        public decimal Price { get; set; }

        public bool IsBooked { get; set; }

        public string Time { get; set; } = "";

        public string Icon { get; set; } = "";
    }
}