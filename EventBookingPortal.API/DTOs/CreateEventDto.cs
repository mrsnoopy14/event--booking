using System;
using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    public class CreateEventDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        [MaxLength(300)]
        public string Location { get; set; } = null!;

        [Required]
        public DateTime EventDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "TotalSeats must be at least 1.")]
        public int TotalSeats { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
