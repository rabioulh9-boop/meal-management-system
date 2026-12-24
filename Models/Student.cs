using System;

namespace meal_management.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string RoomNumber { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public decimal WalletBalance { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}