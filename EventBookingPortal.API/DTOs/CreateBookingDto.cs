using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    // The request payload sent when a user clicks 'Book Now'
    public class CreateBookingDto
    {
        [Required]
        public int EventId { get; set; }

        // Sanity check: We don't want anyone booking 0 seats, or trying to reserve 10,000 at once to exploit the system
        [Range(1, 100, ErrorMessage = "SeatsRequested must be between 1 and 100.")]
        public int SeatsRequested { get; set; }
    }
}
