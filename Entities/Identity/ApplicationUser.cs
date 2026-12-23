using Microsoft.AspNetCore.Identity;

namespace GymSystem_backend.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
