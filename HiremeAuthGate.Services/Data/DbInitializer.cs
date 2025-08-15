using HiremeAuthGate.BusinessModel.BaseViewModel;
using HiremeAuthGate.Services.Interfaces;

namespace HiremeAuthGate.Services.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IAuthService authService)
        {
            // Check if any users exist
            var userRepository = authService.GetType().GetField("users", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(authService) as IUserRepository;
            
            if (userRepository != null && !await userRepository.AnyAsync())
            {
                // Create a demo user
                await authService.RegisterAsync("demo@example.com", "Password123!");
            }
        }
    }
}
