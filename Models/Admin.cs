namespace meal_management.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        public string Name { get; set; } = "";

        public string Username { get; set; } = "";

        public string Password { get; set; } = "";

        public bool IsActive { get; set; }
    }
}