using Microsoft.AspNetCore.Identity;

namespace Bilet13.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public bool isActivated { get; set; }
    }
}
