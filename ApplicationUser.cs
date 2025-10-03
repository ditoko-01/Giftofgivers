using Microsoft.AspNetCore.Identity;

namespace GiftofTheGiversApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
