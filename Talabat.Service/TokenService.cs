using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Identity;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Talabat_APIs.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;


namespace Talabat.Service
{
    public class TokenService : ITokenService
    {
        public IConfiguration _configuration { get; }//To access appsetting
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       
       //Call it in account controller
       //Allow DI in program.cs  for this service
        public async Task<string> CreateTokenAsync(AppUser user, UserManager<AppUser> _userManager)
        {
            //1.Header
            //2.Payload
                //Private Claims Name,Email
                var AuthClaims=new List<Claim>() { 
                new Claim(ClaimTypes.GivenName,user.DisplayName),
                new Claim(ClaimTypes.Email,user.Email)
                
                };

            //Add Role => we need to inject object from usermanger
            var Roles =await  _userManager.GetRolesAsync(user);
            foreach (var role in Roles)
            {
                AuthClaims.Add(new Claim(ClaimTypes.Role,role));
            }
            //3.Signature
            //3.1 Key=> That used to encrypt

            //Key can be changed from environment to another
            //So we will keep it in appsettings
            //var AuthKey = new SymmetricSecurityKey(_configuration["JWT:Key"]);

            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var token = new JwtSecurityToken(

                issuer: _configuration["JWT:ValidIssuer"],//Who Create Token? our app => localhost/BaseURl
                audience: _configuration["JWT:ValidAudience"],
                expires:DateTime.Now.AddDays(double.Parse(_configuration["JWT:DurationInDays"])),
                claims: AuthClaims,//Private Claims
                signingCredentials: new SigningCredentials(AuthKey, SecurityAlgorithms.HmacSha256Signature)//key and algorithm

                ) ;

            return new JwtSecurityTokenHandler().WriteToken(token); 
        }

     
    }
}
