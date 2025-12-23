using System.Threading.Tasks;

namespace BillBlitz.Services
{
    public static class AuthService
    {
        // Simple demo check; replace with real authentication logic
        public static Task<bool> SignInAsync(string email, string password)
        {
            // Demo: any non-empty credentials succeed after small delay
            return Task.Run(async () =>
            {
                await Task.Delay(300);
                return !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password);
            });
        }

        public static Task SignOutAsync()
        {
            // TODO: clear tokens, caches, etc.
            return Task.CompletedTask;
        }
    }
}
