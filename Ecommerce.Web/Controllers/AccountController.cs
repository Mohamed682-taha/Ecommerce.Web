using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.IdentityModels;
using Ecommerce.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.DataTransferObjects.IdentityModelsDto;
using System.Security.Claims;

namespace Presentation.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager,SignInManager<AppUser> _signInManager,
        ITokenService _tokenService,
        IMapper _mapper
        ) : ApiBaseController
    {
        // POST : BaseUrl/api/Account/Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {

            if ( CheckIfEmailExists(registerDto.Email).Result.Value )
                throw new BadRequestException("Email Is Aleardy In Use");

            var user = new AppUser()
            {
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                UserName = registerDto.Email.Split('@')[0],
                PhoneNumber = registerDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user,registerDto.Password);
            if ( !result.Succeeded )
                foreach ( var error in result.Errors )
                {
                    throw new BadRequestException(error.Description);
                }

            var userDto = new UserDto()
            {
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                Token = await _tokenService.CreateTokenAsync(user)
            };
            return Ok(userDto);
        }

        // POST: BaseUrl/api/Account/Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if ( user is null )
                throw new UnAuthorizedException("Invalid Login");
            var result = await _signInManager.CheckPasswordSignInAsync(user,loginDto.Password,false);
            if ( !result.Succeeded )
                throw new UnAuthorizedException("Invalid Login");
            return new UserDto()
            {
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Token = await _tokenService.CreateTokenAsync(user)
            };
        }

        // GET: BaseUrl/api/Account/GetCurrentUser
        [Authorize]
        [HttpGet("GetCurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _userManager.FindByEmailAsync(Email!);
            var returnedUser = new UserDto()
            {
                DisplayName = user!.DisplayName,
                Email = user.Email!,
                Token = await _tokenService.CreateTokenAsync(user)
            };
            return returnedUser;
        }

        // GET : BaseUrl/api/Account/Address
        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var user = await _userManager.FindUserWithAddress(User);
            var mappedAddress = _mapper.Map<Address,AddressDto>(user.Address);
            return Ok(mappedAddress);
        }

        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto dto)
        {
            var user = await _userManager.FindUserWithAddress(User);
            var mappedAddress = _mapper.Map<AddressDto,Address>(dto);
            mappedAddress.Id = user.Address.Id;
            user.Address = mappedAddress;
            var result = await _userManager.UpdateAsync(user);
            if ( !result.Succeeded )
                throw new BadRequestException("Failed To Update Address");
            return Ok(dto);
        }

        [HttpGet("CheckEmailExists")]
        public async Task<ActionResult<bool>> CheckIfEmailExists(string email) => await _userManager.FindByEmailAsync(email) is not null;


    }
}
