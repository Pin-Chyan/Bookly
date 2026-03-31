using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace Bookly.Service
{
    public class UserService : GenericService<User>, IUserService
    {
        public UserService(IGenericRepository<User> repository) : base(repository)
        {
        }
        
        public async Task<User?> GetByEmailAsync(string email)
        {
            var query = await this.repository.GetAllAsync();

            // Not something im familiar with as we have a standalone IDP (IgnoreQueryFilters)
            return await query.IgnoreQueryFilters()
                              .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdNoFilterAsync(long id)
        {
            var query = await this.repository.GetAllAsync();

            return await query.IgnoreQueryFilters()
                              .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
