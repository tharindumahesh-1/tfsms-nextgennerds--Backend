using paymentManager.Models;

namespace paymentManager.Services
{
    public interface IPasswordResetTokenService
    {
        Task<string> GenerateOneTimeToken(string userId);
        Task<PasswordResetToken?> ValidateToken(string token);
        Task InvalidateToken(string token);
    }
}
