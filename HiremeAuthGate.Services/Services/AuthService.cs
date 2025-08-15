using HiremeAuthGate.BusinessModel.BaseViewModel;
using HiremeAuthGate.Services.Interfaces;

namespace HiremeAuthGate.Services.Services
{
    public class AuthService(IUserRepository users) : IAuthService
    {

        public async Task<User?> AuthenticateAsync(string email, string password, CancellationToken ct = default)
        {
            var existing = await users.GetByEmailAsync(email, ct);
            if (existing is null) return null;
            return BCrypt.Net.BCrypt.Verify(password, existing.PasswordHash) ? existing : null;
        }

        public async Task<User> RegisterAsync(string email, string password, CancellationToken ct = default)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User { Email = email, PasswordHash = hash };
            await users.AddAsync(user, ct);
            await users.SaveChangesAsync(ct);
            return user;
        }
    }
}
