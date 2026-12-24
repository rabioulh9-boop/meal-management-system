namespace meal_management.Models
{
    public class AdminMealsViewModel
    {
        public List<AdminMealRowViewModel> Meals { get; set; } = new();
    }

    public class AdminMealRowViewModel
    {
        public int MealRateId { get; set; }
        public string MealType { get; set; } = "";
        public decimal Price { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EditMealDescriptionViewModel
    {
        public int MealRateId { get; set; }
        public string MealType { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
