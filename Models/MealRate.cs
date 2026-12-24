using System;

namespace meal_management.Models
{
    public class MealRate
    {
        public int MealRateId { get; set; }

        public string MealType { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}