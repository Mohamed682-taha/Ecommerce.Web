using DomainLayer.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Ecommerce.Web.Extensions
{
    public static class UserManagerExtension
    {
        public static async Task<AppUser> FindUserWithAddress(this UserManager<AppUser> userManager,ClaimsPrincipal user)
        {
            var email = user.FindFirstValue(ClaimTypes.Email);
            var appUser = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);
            return appUser!;
        }
    }
}
