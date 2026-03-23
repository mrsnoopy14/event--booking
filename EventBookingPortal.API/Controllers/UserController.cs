using Microsoft.AspNetCore.Mvc;
using EventBookingPortal.API.Services;
using EventBookingPortal.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace EventBookingPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Guarding this! Only Admins should be snooping on the entire user list.
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }
    }
}
