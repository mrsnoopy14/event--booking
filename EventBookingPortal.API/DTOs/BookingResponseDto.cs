git statususing System;

namespace EventBookingPortal.API.DTOs
{
    // A clean snapshot of a user's booking, complete with some handy details about the event so the frontend doesn't need to make extra API calls
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        
        // We include these so the 'My Bookings' page can show a nice summary without extra fetching
        public string EventTitle { get; set; } = null!;
        public string EventLocation { get; set; } = null!;
        public DateTime EventDate { get; set; }
        
        public int SeatsBooked { get; set; }
        
        // Nice human-readable status flag ("Confirmed" or "Cancelled")
        public string Status { get; set; } = null!;
        
        public DateTime BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
    }
}
