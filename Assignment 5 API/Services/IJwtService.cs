using WebApplication1.Entities;

namespace WebApplication1.Services
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user, IEnumerable<string> roles);
    }
}
