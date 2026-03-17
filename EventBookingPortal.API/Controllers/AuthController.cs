using Microsoft.AspNetCore.Mvc;
using EventBookingPortal.API.DTOs;
using EventBookingPortal.API.Models;
using EventBookingPortal.API.Services;
using BCrypt.Net;

namespace EventBookingPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        public AuthController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            // Check if email already exists
            var existingUser = await _userService.GetUserByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest("Email already registered.");

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userService.AddUserAsync(user);
            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            var user = await _userService.GetUserByEmailAsync(dto.Email);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            bool valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!valid)
                return Unauthorized("Invalid email or password.");

            var token = _jwtService.GenerateToken(user);
            return Ok(new { token });
        }
        }
    }
}
