using Microsoft.AspNetCore.Identity;
using Talabat.Core.Entities.Identity;

namespace Talabat_APIs.Services.Interfaces
{
    public interface ITokenService
    {
         Task<string> CreateTokenAsync(AppUser appUser, UserManager<AppUser> _userManager);
    }
}
