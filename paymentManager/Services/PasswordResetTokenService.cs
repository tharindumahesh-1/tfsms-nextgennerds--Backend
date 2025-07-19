using Microsoft.EntityFrameworkCore;
using System;
using paymentManager.Models;
using paymentManager.Data;

namespace paymentManager.Services
{
    public class PasswordResetTokenService : IPasswordResetTokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public PasswordResetTokenService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string> GenerateOneTimeToken(string userId)
        {
            var token = Guid.NewGuid().ToString("N"); // Generate a unique token
            var expiryMinutes = _configuration.GetValue<int>("AppSettings:PasswordResetTokenExpiryMinutes", 30); // Default 30 mins

            var passwordResetToken = new PasswordResetToken
            {
                UserId = userId,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes),
                IsUsed = false
            };

            _context.PasswordResetTokens.Add(passwordResetToken);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task<PasswordResetToken?> ValidateToken(string token)
        {
            var tokenRecord = await _context.PasswordResetTokens
                                            .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);
            return tokenRecord;
        }

        public async Task InvalidateToken(string token)
        {
            var tokenRecord = await _context.PasswordResetTokens.FirstOrDefaultAsync(t => t.Token == token);
            if (tokenRecord != null)
            {
                tokenRecord.IsUsed = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
