namespace paymentManager.Models
{
    // This DTO is used for transferring user profile data between backend and frontend.
    // Properties are PascalCase to match Angular's typical expectations.
    public class UserProfileDto
    {
        public string Id { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string Role { get; set; } = null!; // Current role
    }
}
