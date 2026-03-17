using System;

namespace EventBookingPortal.API.DTOs
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string EventTitle { get; set; } = null!;
        public string EventLocation { get; set; } = null!;
        public DateTime EventDate { get; set; }
        public int SeatsBooked { get; set; }
        public string Status { get; set; } = null!;
        public DateTime BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
    }
}
