using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public int EventId { get; set; }

        [Range(1, 100, ErrorMessage = "SeatsRequested must be between 1 and 100.")]
        public int SeatsRequested { get; set; }
    }
}
