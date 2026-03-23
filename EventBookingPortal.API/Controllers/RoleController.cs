using Microsoft.AspNetCore.Mvc;
using EventBookingPortal.API.Services;
using EventBookingPortal.API.Models;

namespace EventBookingPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet] // We don't restrict this so the frontend can easily grab the list of available roles for the signup page
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }
    }
}
