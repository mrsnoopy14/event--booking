using EventBookingPortal.API.Models;

namespace EventBookingPortal.API.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
