using System;
using System.Collections.Generic;

namespace meal_management.Models
{
    public class MealBookingViewModel
    {
        public DateTime SelectedDate { get; set; }

        public decimal WalletBalance { get; set; }

        public List<MealBookingItemViewModel> Meals { get; set; }
            = new List<MealBookingItemViewModel>();

        public List<RecentBookingViewModel> RecentBookings { get; set; }
            = new List<RecentBookingViewModel>();
    }


    public class MealBookingItemViewModel
    {
        public int MealRateId { get; set; }

        public string MealType { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public bool IsBooked { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;
    }


    public class RecentBookingViewModel
    {
        public string MealType { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; } 
    }
}