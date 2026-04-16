using Microsoft.AspNetCore.Identity;

namespace CalorieTracker.Models
{
    public class AppUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public double? Weight { get; set; }
}
    }