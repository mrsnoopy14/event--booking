using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Models;
using EventBookingPortal.API.Repositories;
using Microsoft.EntityFrameworkCore;
using EventBookingPortal.API.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly EventBookingDbContext _context;

        public EventService(IEventRepository eventRepository, EventBookingDbContext context)
        {
            _eventRepository = eventRepository;
            _context = context;
        }

        public async Task<(IEnumerable<EventResponseDto> Items, int TotalCount)> GetAllEventsAsync(EventFilterParams filters)
        {
            // Build query using LINQ
            var query = _context.Events.Include(e => e.Creator).AsQueryable();

            // Filtering
            if (!string.IsNullOrWhiteSpace(filters.Search))
                query = query.Where(e =>
                    e.Title.ToLower().Contains(filters.Search.ToLower()) ||
                    e.Description.ToLower().Contains(filters.Search.ToLower()));

            if (!string.IsNullOrWhiteSpace(filters.Location))
                query = query.Where(e => e.Location.ToLower().Contains(filters.Location.ToLower()));

            if (filters.DateFrom.HasValue)
                query = query.Where(e => e.EventDate >= filters.DateFrom.Value);

            if (filters.DateTo.HasValue)
                query = query.Where(e => e.EventDate <= filters.DateTo.Value);

            if (filters.MinPrice.HasValue)
                query = query.Where(e => e.Price >= filters.MinPrice.Value);

            if (filters.MaxPrice.HasValue)
                query = query.Where(e => e.Price <= filters.MaxPrice.Value);

            var totalCount = await query.CountAsync();

            // Pagination
            var items = await query
                .OrderBy(e => e.EventDate)
                .Skip((filters.Page - 1) * filters.PageSize)
                .Take(filters.PageSize)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    TotalSeats = e.TotalSeats,
                    AvailableSeats = e.AvailableSeats,
                    Price = e.Price,
                    CreatedBy = e.Creator.FullName,
                    CreatedAt = e.CreatedAt
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<EventResponseDto?> GetEventByIdAsync(int id)
        {
            var e = await _eventRepository.GetByIdAsync(id);
            if (e == null) return null;

            return new EventResponseDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Location = e.Location,
                EventDate = e.EventDate,
                TotalSeats = e.TotalSeats,
                AvailableSeats = e.AvailableSeats,
                Price = e.Price,
                CreatedBy = e.Creator?.FullName ?? "Admin",
                CreatedAt = e.CreatedAt
            };
        }

        public async Task<EventResponseDto> AddEventAsync(CreateEventDto dto, int adminUserId)
        {
            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                EventDate = dto.EventDate,
                TotalSeats = dto.TotalSeats,
                AvailableSeats = dto.TotalSeats,
                Price = dto.Price,
                CreatedBy = adminUserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _eventRepository.AddAsync(ev);

            // Reload with Creator included
            return (await GetEventByIdAsync(ev.Id))!;
        }

        public async Task<EventResponseDto?> UpdateEventAsync(int id, UpdateEventDto dto)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null) return null;

            if (dto.Title != null) ev.Title = dto.Title;
            if (dto.Description != null) ev.Description = dto.Description;
            if (dto.Location != null) ev.Location = dto.Location;
            if (dto.EventDate.HasValue) ev.EventDate = dto.EventDate.Value;
            if (dto.Price.HasValue) ev.Price = dto.Price.Value;

            if (dto.TotalSeats.HasValue)
            {
                // Adjust available seats proportionally when total seats change
                var diff = dto.TotalSeats.Value - ev.TotalSeats;
                ev.TotalSeats = dto.TotalSeats.Value;
                ev.AvailableSeats = Math.Max(0, ev.AvailableSeats + diff);
            }

            ev.UpdatedAt = DateTime.UtcNow;
            await _eventRepository.UpdateAsync(ev);

            return await GetEventByIdAsync(ev.Id);
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null) return false;

            await _eventRepository.DeleteAsync(id);
            return true;
        }
    }
}
