using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.IdentityModelsDto
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
    }
}
