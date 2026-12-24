namespace meal_management.Models
{
    public class AdminStudentsViewModel
    {
        public string StatusFilter { get; set; } = "All";
        public string SearchQuery { get; set; } = "";
        public List<AdminStudentRowViewModel> Students { get; set; } = new();
    }

    public class AdminStudentRowViewModel
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal WalletBalance { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AddEditStudentViewModel
    {
        public int? StudentId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public string Password { get; set; } = "";
        public decimal WalletBalance { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
