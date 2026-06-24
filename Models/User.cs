namespace SmartPayAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string MobileNumber { get; set; }
        public required string PasswordHash { get; set; }
        public required string Status { get; set; } = "Pending";
        public required decimal Balance { get; set; } = 0;
        public required string Role { get; set; } = "User";

         
}
}
