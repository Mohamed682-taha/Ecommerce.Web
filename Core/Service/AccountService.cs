using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceAbstraction;
using Shared.DataTransferObjects.IdentityModelsDto;

namespace Service
{
    public class AccountService(
        UserManager<AppUser> _userManager,
        SignInManager<AppUser> _signInManager,
        ITokenService _tokenService,
        IMapper _mapper
        ) : IAccountService
    {
        public async Task<bool> CheckEmailExistsAsync(string email) => await _userManager.FindByEmailAsync(email) is not null;

        public async Task<AddressDto> GetCurrentUserAddressAsync(string email)
        {
            var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);
            var mappedAddress = _mapper.Map<Address,AddressDto>(user!.Address);
            return mappedAddress;
        }

        public async Task<UserDto> GetCurrentUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            var returnedUser = new UserDto()
            {
                DisplayName = user!.DisplayName,
                Email = user.Email!,
                Token = await _tokenService.CreateTokenAsync(user)
            };
            return returnedUser;
        }

        public async Task<UserDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if ( user is null )
                throw new UnAuthorizedException("Invalid Login");
            var result = await _signInManager.CheckPasswordSignInAsync(user,dto.Password,false);
            if ( !result.Succeeded )
                throw new UnAuthorizedException("Invalid Login");
            return new UserDto()
            {
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Token = await _tokenService.CreateTokenAsync(user)
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterDto dto)
        {
            var user = new AppUser()
            {
                Email = dto.Email,
                DisplayName = dto.DisplayName,
                UserName = dto.Email.Split('@')[0],
                PhoneNumber = dto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user,dto.Password);
            if ( !result.Succeeded )
                foreach ( var error in result.Errors )
                {
                    throw new BadRequestException(error.Description);
                }

            var userDto = new UserDto()
            {
                Email = dto.Email,
                DisplayName = dto.DisplayName,
                Token = await _tokenService.CreateTokenAsync(user)
            };
            return userDto;
        }

        public async Task<AddressDto> UpdateCurrentUserAddressAsync(string email,AddressDto dto)
        {
            var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);
            var mappedAddress = _mapper.Map<AddressDto,Address>(dto);
            mappedAddress.Id = user!.Address.Id;
            user.Address = mappedAddress;
            var result = await _userManager.UpdateAsync(user);
            if ( !result.Succeeded )
                throw new BadRequestException("Failed To Update Address");
            return dto;
        }
    }
}
