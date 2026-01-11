using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Talabat.Core.Entities.Identity;

namespace Talabat_APIs.Extensions
{
    public  static class UserManagerExtensions
    {

        public static async Task<AppUser?> FindUserWithAddressAsync(this UserManager<AppUser> userManager,ClaimsPrincipal User)
        //ClaimsPrincipal is the type of User Attribute that we inherited from BaseController
        {
            var userEmail=User.FindFirstValue(ClaimTypes.Email);
            var user=await userManager.Users.Include(E=>E.Address).FirstOrDefaultAsync(U=>U.Email==userEmail);
            return user;
        }
    }
}
