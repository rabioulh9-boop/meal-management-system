using System.ComponentModel.DataAnnotations;

namespace meal_management.Models
{
    public class WalletRechargeRequestViewModel
    {
        public int RequestId { get; set; }

        [Required, Range(typeof(decimal), "1", "1000000")]
        public decimal Amount { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "bKash number")]
        public string BkashNumber { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Transaction ID")]
        public string TransactionId { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }

    public class AdminRechargeRequestViewModel
    {
        public int RequestId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal Amount { get; set; }
        public string BkashNumber { get; set; } = "";
        public string TransactionId { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
