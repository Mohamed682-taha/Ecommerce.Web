using Shared.DataTransferObjects.IdentityModelsDto;
using System.Security.Claims;

namespace ServiceAbstraction
{
    public interface IAccountService
    {
        Task<UserDto> RegisterAsync(RegisterDto dto);
        Task<UserDto> LoginAsync(LoginDto dto);
        Task<UserDto> GetCurrentUserAsync(string email);
        Task<AddressDto> GetCurrentUserAddressAsync(string email);
        Task<AddressDto> UpdateCurrentUserAddressAsync(string email,AddressDto dto);
        Task<bool> CheckEmailExistsAsync(string email);
    }
}
