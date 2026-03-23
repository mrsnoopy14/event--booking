using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Services;
using System.Security.Claims;

namespace EventBookingPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        /// <summary>Get all events with optional filtering and pagination.</summary>
        [HttpGet]
        [AllowAnonymous] // Anyone surfing the site should be able to see upcoming events
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? location,
            [FromQuery] DateTime? dateFrom,
            [FromQuery] DateTime? dateTo,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            // Sanity check page numbers just in case the frontend sends something weird
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var filters = new EventFilterParams
            {
                Search = search,
                Location = location,
                DateFrom = dateFrom,
                DateTo = dateTo,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Page = page,
                PageSize = pageSize
            };

            // Grab the filtered slice of events plus the total count (useful for pagination math)
            var (items, totalCount) = await _eventService.GetAllEventsAsync(filters);

            return Ok(new
            {
                data = items,
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            });
        }

        /// <summary>Get a single event by ID.</summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            
            // Return a 404 if someone tries to look up an event that doesn't exist anymore
            if (ev == null)
                return NotFound(new { error = $"Event with ID {id} not found." });

            return Ok(ev);
        }

        /// <summary>Create a new event. Admin only.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")] // Guard this! We don't want regular users creating events.
        public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
        {
            // The framework auto-validates based on DTO attributes, so bounce them back if invalid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Pluck the Admin's user ID right out of their JWT
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);

            var created = await _eventService.AddEventAsync(dto, userId);
            
            // Return 201 Created Status with a link to the new resource
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Update an existing event. Admin only.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEventDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _eventService.UpdateEventAsync(id, dto);
            if (updated == null)
                return NotFound(new { error = $"Event with ID {id} not found." });

            return Ok(updated);
        }

        /// <summary>Delete an event. Admin only.</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _eventService.DeleteEventAsync(id);
            if (!success)
                return NotFound(new { error = $"Event with ID {id} not found." });

            return Ok(new { message = $"Event {id} deleted successfully." });
        }
    }
}
