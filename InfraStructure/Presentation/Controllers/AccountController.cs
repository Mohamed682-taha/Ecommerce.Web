using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.IdentityModelsDto;
using System.Security.Claims;

namespace Presentation.Controllers
{
    public class AccountController(IServiceManager _serviceManager) : ApiBaseController
    {
        // POST : BaseUrl/api/Account/Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            if ( CheckIfEmailExists(registerDto.Email).Result.Value )
                return BadRequest("Email is already in use");
            var user = await _serviceManager.accountService.RegisterAsync(registerDto);
            return user;
        }

        // POST: BaseUrl/api/Account/Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _serviceManager.accountService.LoginAsync(loginDto);
            return user;
        }

        // GET: BaseUrl/api/Account/GetCurrentUser
        [Authorize]
        [HttpGet("GetCurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _serviceManager.accountService.GetCurrentUserAsync(Email!);
            return user;
        }

        // GET : BaseUrl/api/Account/Address
        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var address = await _serviceManager.accountService.GetCurrentUserAddressAsync(email!);
            return address;
        }

        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto dto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var addressDto = await _serviceManager.accountService.UpdateCurrentUserAddressAsync(email!,dto);
            return addressDto;
        }

        [HttpGet("CheckEmailExists")]
        public async Task<ActionResult<bool>> CheckIfEmailExists(string email) => await _serviceManager.accountService.CheckEmailExistsAsync(email);


    }
}
