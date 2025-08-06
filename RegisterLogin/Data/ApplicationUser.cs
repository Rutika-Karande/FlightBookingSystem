
using Microsoft.AspNetCore.Identity;

namespace RegisterLogin.Data
{
    public class ApplicationUser:IdentityUser
    {
        public string Name { get; set; }
    }
}
