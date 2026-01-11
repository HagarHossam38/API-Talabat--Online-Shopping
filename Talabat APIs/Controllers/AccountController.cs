using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.Core.Entities.Identity;
using Talabat_APIs.DTOs;
using Talabat_APIs.Errors;
using Talabat_APIs.Extensions;
using Talabat_APIs.Services.Interfaces;

namespace Talabat_APIs.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class AccountController : BaseAPIController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager
            ,ITokenService tokenService,
            IMapper mapper)
        {
            _userManager = userManager;
           _signInManager = signInManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }



        //Login

        [HttpPost("Login")] //POST: api/Accounts/Login
        public async Task<ActionResult<UserDto>> Login(LoginDto model)
        {
            
            //Who are you? Check Email
          var user=  await _userManager.FindByEmailAsync(model.Email);
            if (!string.IsNullOrEmpty(model.Password)) { }
            if (user is  null)
            {
                return Unauthorized(new ApiResponse(401));
            }
            //To Check password we need to inject object from sign in manager
           var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded) return Unauthorized(new ApiResponse(401));




            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,

                Email = user.Email,
                Token = await _tokenService.CreateTokenAsync(user, _userManager)


            }); ;
        }


        //Register
        [HttpPost("Register")]//POST: api/Accounts/Register
        public async Task<ActionResult<UserDto>> Register(RegisterDto model)
        {
            if (CheckEmailExists(model.Email).Result.Value) { 
                //We wanna this methiod work sync not async
                // because we need to check email first before execute the rest of function
                return BadRequest(new ApiResponse(400,"Email is already exists")); 
            }
            var user = new AppUser() {
                DisplayName= model.DisplayName,

                Email = model.Email,
                UserName= model.Email.Split("@")[0],
                PhoneNumber= model.PhoneNumber
            
            };
     
          var identityResult=await  _userManager.CreateAsync(user,model.Password);
            if (!identityResult.Succeeded) 
                return BadRequest(new ApiResponse(400));

            var ReturnUser = new UserDto()
            {
                DisplayName = model.DisplayName,

                Email = model.Email,
                Token = await _tokenService.CreateTokenAsync(user, _userManager)


            };
            return Ok(ReturnUser); //We wanna return object from User Dto
        }




        [Authorize]

        [HttpGet("GetCurrentUser")]//baseURl/api/account/GetCurrentUser
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            //Returns the currently logged in user

            //(User) is inherited from ControllerBase Class
            //User=> represent the person who called this endpoint
            var userEmail= User.FindFirstValue(ClaimTypes.Email);
            var user= await _userManager.FindByEmailAsync(userEmail);
            return Ok(new UserDto()
            {

                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenService.CreateTokenAsync(user,_userManager)

            }); ;


        }


        [Authorize]
        [HttpGet("GetCurrentUserAddress")]//baseURl/api/account/GetCurrentUserAddress
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
          var user= await _userManager.FindUserWithAddressAsync(User);
          var mappedAddress=  _mapper.Map<Address, AddressDto>(user.Address);
            return Ok(mappedAddress);
            //Adress = null => Ef Core doesn't load navigational property
            //is there any method that can load navigational property? No,But you can create 
            //an Extension Method
        }

        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress(AddressDto model)
        {
            var user = await _userManager.FindUserWithAddressAsync(User);
           var address= _mapper.Map<AddressDto, Address>(model);
           user.Address = address;
            var Result=  await _userManager.UpdateAsync(user);
            if (!Result.Succeeded) {return BadRequest(new ApiResponse(400));
            }

           
            return Ok(model);


        }

       [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmailExists(string email)
        {
            //To prevent user from creating 2 accounts with the same email
          //var user= await  _userManager.FindByEmailAsync(email);
          //  if (user is  null)
          //      return false;
          //  return true;

            return await  _userManager.FindByEmailAsync(email) is not null;


        }
    }
}
