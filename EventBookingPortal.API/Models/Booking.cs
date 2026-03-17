using System;

namespace EventBookingPortal.API.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
        public int SeatsBooked { get; set; }
        public string Status { get; set; } = "Confirmed";
        public DateTime BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
    }
}
