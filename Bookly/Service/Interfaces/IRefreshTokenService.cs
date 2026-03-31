using Bookly.Entity.Models;

namespace Bookly.Service.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(long userId);

        Task<RefreshToken?> ValidateAsync(string token);

        Task RevokeAsync(string token);
    }
}
