using Microsoft.AspNetCore.Identity;

namespace SmartClinic.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? Address { get; set; }
    }
}
