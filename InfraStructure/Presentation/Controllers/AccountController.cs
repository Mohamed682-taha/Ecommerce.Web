using DomainLayer.Exceptions;
using DomainLayer.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.DataTransferObjects.IdentityModelsDto;

namespace Presentation.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager) : ApiBaseController
    {
        // POST : BaseUrl/api/Account/Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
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
                Token = "this is a token"
            };
            return Ok(userDto);
        }
    }
}
