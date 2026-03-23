using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System;

namespace EventBookingPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Everyone needs to be logged in for these endpoints
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] // Only admins can see all bookings on the platform
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = GetUserId();
            var bookings = await _bookingService.GetMyBookingsAsync(userId);
            
            return Ok(bookings);
        }

        [HttpPost]
        [Authorize(Roles = "User")] // Regular users make bookings
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
        {
            // Reject empty or invalid payloads right away
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var userId = GetUserId();
                var result = await _bookingService.CreateBookingAsync(dto, userId);
                
                // Return 201 Created and point to the "my bookings" endpoint
                return CreatedAtAction(nameof(GetMyBookings), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                // Catch overbooking attempts and return a clean 400 Bad Request
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            try
            {
                var userId = GetUserId();
                var isAdmin = User.IsInRole("Admin");

                var success = await _bookingService.CancelBookingAsync(id, userId, isAdmin);
                if (!success) return NotFound(new { error = $"Booking with ID {id} not found." });

                return Ok(new { message = "Booking cancelled successfully." });
            }
            catch (UnauthorizedAccessException)
            {
                // Forbid users from cancelling other users' bookings
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                // Already cancelled, invalid states, etc.
                return BadRequest(new { error = ex.Message });
            }
        }

        // Helper to cleanly extract the ID from the JWT token
        private int GetUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) 
                     ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);

            if (claim == null || !int.TryParse(claim, out var userId))
                throw new UnauthorizedAccessException("User not found in token.");

            return userId;
        }
    }
}
