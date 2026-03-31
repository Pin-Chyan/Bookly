using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

using Microsoft.EntityFrameworkCore;

using System.Security.Cryptography;

namespace Bookly.Service
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly ApplicationContext context;
        private readonly IConfiguration config;

        public RefreshTokenService(ApplicationContext context, IConfiguration config)
        {
            this.context = context;
            this.config  = config;
        }

        public async Task<string> CreateAsync(long userId)
        {
            var token       = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expiryHours = int.Parse(this.config["JwtSettings:RefreshTokenExpiryHours"]!);

            var refreshToken = new RefreshToken
            {
                UserId    = userId,
                Token     = token,
                ExpiresAt = DateTime.UtcNow.AddHours(expiryHours)
            };

            this.context.Set<RefreshToken>().Add(refreshToken);
            await this.context.SaveChangesAsync();

            return token;
        }

        public async Task<RefreshToken?> ValidateAsync(string token)
        {
            return await this.context.Set<RefreshToken>()
                .FirstOrDefaultAsync(r => r.Token == token
                                       && !r.IsRevoked
                                       && r.ExpiresAt > DateTime.UtcNow);
        }

        public async Task RevokeAsync(string token)
        {
            var refreshToken = await this.context.Set<RefreshToken>()
                .FirstOrDefaultAsync(r => r.Token == token);

            if (refreshToken == null)
            {
                return;
            }

            refreshToken.IsRevoked = true;
            await this.context.SaveChangesAsync();
        }
    }
}
