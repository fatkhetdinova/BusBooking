using Microsoft.AspNetCore.Identity;

namespace BusBooking.Models
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}