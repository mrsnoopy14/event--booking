using EventBookingPortal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Repositories
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(int id);
        Task AddAsync(Role role);
        Task UpdateAsync(Role role);
        Task DeleteAsync(int id);
    }
}
