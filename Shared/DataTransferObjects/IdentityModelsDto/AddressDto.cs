using System.Text.Json.Serialization;

namespace Shared.DataTransferObjects.IdentityModelsDto
{
    public class AddressDto
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Street { get; set; } = null!;
    }
}
