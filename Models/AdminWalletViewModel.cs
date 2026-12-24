namespace meal_management.Models
{
    public class AdminWalletViewModel
    {
        public List<AdminStudentOptionViewModel> Students { get; set; } = new();
        public List<AdminRechargeRequestViewModel> Requests { get; set; } = new();
    }
}
