using System;
using System.Collections.Generic;

namespace EventBookingPortal.API.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime EventDate { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }
        public int CreatedBy { get; set; }
        public User Creator { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
