using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Services
{
    public class EventFilterParams
    {
        public string? Search { get; set; }
        public string? Location { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public interface IEventService
    {
        Task<(IEnumerable<EventResponseDto> Items, int TotalCount)> GetAllEventsAsync(EventFilterParams filters);
        Task<EventResponseDto?> GetEventByIdAsync(int id);
        Task<EventResponseDto> AddEventAsync(CreateEventDto dto, int adminUserId);
        Task<EventResponseDto?> UpdateEventAsync(int id, UpdateEventDto dto);
        Task<bool> DeleteEventAsync(int id);
    }
}
