using DomainLayer.Models.IdentityModels;

namespace DomainLayer.Interfaces
{
    public interface ITokenService
    {

        Task<string> CreateTokenAsync(AppUser user);

    }
}
