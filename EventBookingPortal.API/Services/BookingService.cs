using EventBookingPortal.API.Data;
using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventBookingPortal.API.Services
{
    public class BookingService : IBookingService
    {
        private readonly EventBookingDbContext _context;

        public BookingService(EventBookingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            // Get all bookings with event details, newest first
            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            return bookings.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetMyBookingsAsync(int userId)
        {
            // Filter bookings for the logged-in user
            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            return bookings.Select(MapToResponseDto);
        }

        public async Task<BookingResponseDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return null;
            return MapToResponseDto(booking);
        }

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto, int userId)
        {
            // Use a database transaction here to prevent concurrent overbooking issues
            // (e.g., if two people try to book the last seat at the exact same time)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == dto.EventId);
                
                if (ev == null)
                    throw new InvalidOperationException("Event not found.");

                // Check if we hit the limit
                if (ev.AvailableSeats < dto.SeatsRequested)
                    throw new InvalidOperationException($"Not enough seats available. Only {ev.AvailableSeats} seats left.");

                var booking = new Booking
                {
                    EventId = dto.EventId,
                    UserId = userId,
                    SeatsBooked = dto.SeatsRequested,
                    BookedAt = DateTime.UtcNow
                };

                // Deduct the seats safely
                ev.AvailableSeats -= dto.SeatsRequested;

                await _context.Bookings.AddAsync(booking);
                await _context.SaveChangesAsync();
                
                // Commit the changes to DB
                await transaction.CommitAsync();

                return await GetBookingByIdAsync(booking.Id) ?? MapToResponseDto(booking);
            }
            catch
            {
                // Rollback if anything goes wrong during the process
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CancelBookingAsync(int id, int userId, bool isAdmin)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return false;

            // Security check: only admins or the person who booked it can cancel
            if (!isAdmin && booking.UserId != userId)
                throw new UnauthorizedAccessException("You are not authorized to cancel this booking.");

            // Already cancelled, skip
            if (booking.CancelledAt != null)
                throw new InvalidOperationException("Booking is already cancelled.");

            booking.CancelledAt = DateTime.UtcNow;
            
            // Give the seats back to the event pool
            booking.Event.AvailableSeats += booking.SeatsBooked;

            await _context.SaveChangesAsync();
            return true;
        }

        private static BookingResponseDto MapToResponseDto(Booking b)
        {
            return new BookingResponseDto
            {
                Id = b.Id,
                EventId = b.EventId,
                EventTitle = b.Event?.Title ?? "Unknown Event",
                EventLocation = b.Event?.Location ?? "Unknown Location",
                EventDate = b.Event?.EventDate ?? DateTime.MinValue,
                SeatsBooked = b.SeatsBooked,
                Status = b.CancelledAt.HasValue ? "Cancelled" : "Confirmed",
                BookedAt = b.BookedAt,
                CancelledAt = b.CancelledAt
            };
        }
    }
}
