using EventBookingPortal.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();
        Task<IEnumerable<BookingResponseDto>> GetMyBookingsAsync(int userId);
        Task<BookingResponseDto?> GetBookingByIdAsync(int id);
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto, int userId);
        Task<bool> CancelBookingAsync(int id, int userId, bool isAdmin);
    }
}
