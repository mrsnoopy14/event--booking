using EventBookingPortal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task<Event?> GetByIdAsync(int id);
        Task AddAsync(Event ev);
        Task UpdateAsync(Event ev);
        Task DeleteAsync(int id);
    }
}
