using System.ComponentModel.DataAnnotations;

namespace EventBookingPortal.API.DTOs
{
    public class RegisterUserDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = null!;

        public int RoleId { get; set; } = 2; // Default to "User"
    }
}
