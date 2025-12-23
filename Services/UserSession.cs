namespace BillBlitz.Services
{
    // A static class to hold the currently logged-in user's data globally
    public static class UserSession
    {
        public static string Username { get; set; }
        public static string Email { get; set; }
        public static string Role { get; set; } = "Admin"; // Defaulting to Admin
    }
}