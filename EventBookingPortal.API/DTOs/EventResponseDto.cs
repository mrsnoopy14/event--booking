using System;

namespace EventBookingPortal.API.DTOs
{
    // The clean slice of event data we actually send back to the frontend (hides internal database relations)
    public class EventResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime EventDate { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; } // The live counter of how many tickets are actually left
        public decimal Price { get; set; }
        public string CreatedBy { get; set; } = null!; // We resolve the Admin's full name here so the frontend doesn't have to
        public DateTime CreatedAt { get; set; }
    }
}
