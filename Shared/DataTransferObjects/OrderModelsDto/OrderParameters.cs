using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.OrderModelsDto
{
    public class OrderParameters
    {
        [Required]
        public string BasketId { get; set; }
        [Required]
        public AddressOrderDto ShippingAddress { get; set; }
        private int deliveryMethodId;
        [Required]
        public int DeliveryMethodId
        {
            get { return deliveryMethodId; }
            set { deliveryMethodId = value <= 0 ? 1 : value; }
        }

    }
}
