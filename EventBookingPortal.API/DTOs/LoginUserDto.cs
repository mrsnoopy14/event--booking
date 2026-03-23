namespace EventBookingPortal.API.DTOs
{
    // Simple, straightforward payload for when users want to log into their account
    public class LoginUserDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
