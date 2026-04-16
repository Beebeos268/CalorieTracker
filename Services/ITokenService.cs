using CalorieTracker.Models;

namespace CalorieTracker.Services
{
    public interface ITokenService
    {
        Task<string> CreateToken(AppUser user);
    }
}