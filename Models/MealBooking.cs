using System;

namespace meal_management.Models
{
    public class MealBooking
    {
        public int BookingId { get; set; }

        public int StudentId { get; set; }

        public int MealRateId { get; set; }

        public DateTime BookingDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime BookedAt { get; set; }

        public DateTime? CancelledAt { get; set; }
    }
}