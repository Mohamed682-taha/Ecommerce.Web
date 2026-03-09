using Microsoft.AspNetCore.Identity;

namespace DomainLayer.Models.IdentityModels
{
    public class AppUser : IdentityUser
    {
        public string DisplayName { get; set; } = null!;
        public Address Address { get; set; } = null!;
    }
}
