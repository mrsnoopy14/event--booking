using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    // The payload a new user sends us when they sign up
    public class RegisterUserDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress] // ASP.NET automatically ensures this is a validly formatted email
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = null!;

        public int RoleId { get; set; } = 2; // Automatically default folks to the standard "User" role
    }
}
