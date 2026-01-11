using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Identity;

namespace Talabat.Repository.Identity
{
    public class AppIdentityDbContextSeed
    {

        //Call These method in main fn
        public static async Task SeedUsersAsyn(UserManager<AppUser> _userManager)
        {
            //We will not inject object from AppIdentityDbContext class
            //we has (User Manager) Service in the Identity entity package
            //that can deal with Database

            if (_userManager.Users.Count() == 0)
            {
                var _user = new AppUser()
                {
                    DisplayName = "Hagar Hossam",
                    Email = "Hagar@gmail.com",
                    UserName="HagarHossam",
                    PhoneNumber = "01454873234",

                };
                await _userManager.CreateAsync(_user,"Hagar@38"); //Second Parameter: Password

            }
        }
    }
}
