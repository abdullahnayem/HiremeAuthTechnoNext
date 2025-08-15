using HiremeAuthGate.BusinessModel.BaseViewModel;

namespace HiremeAuthGate.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string email, string password, CancellationToken ct = default);
        Task<User> RegisterAsync(string email, string password, CancellationToken ct = default);
    }
}
