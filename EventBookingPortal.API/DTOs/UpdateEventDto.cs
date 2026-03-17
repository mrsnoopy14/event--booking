using System;
using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    public class UpdateEventDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [MaxLength(300)]
        public string? Location { get; set; }

        public DateTime? EventDate { get; set; }

        [Range(1, int.MaxValue)]
        public int? TotalSeats { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }
    }
}
