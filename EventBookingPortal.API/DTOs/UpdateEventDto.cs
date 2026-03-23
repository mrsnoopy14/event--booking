using System;
using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    // The payload for tweaking an existing event. All fields are optional because the admin might just want to change one thing.
    public class UpdateEventDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [MaxLength(300)]
        public string? Location { get; set; }

        public DateTime? EventDate { get; set; }

        [Range(1, int.MaxValue)]
        public int? TotalSeats { get; set; } // If we increase this, we'll automatically adjust the AvailableSeats pool too!

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }
    }
}
