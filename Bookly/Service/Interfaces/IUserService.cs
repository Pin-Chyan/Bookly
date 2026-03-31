using Bookly.Entity.Models;

namespace Bookly.Service.Interfaces
{
    public interface IUserService : IGenericService<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdNoFilterAsync(long id);
    }
}
