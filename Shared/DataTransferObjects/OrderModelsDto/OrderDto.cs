namespace Shared.DataTransferObjects.OrderModelsDto
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string BuyerEmail { get; set; } = null!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public string Status { get; set; } = "Pending";
        public AddressOrderDto ShippingAddress { get; set; } = null!;
        public DeliveryMethodDto DeliveryMethod { get; set; } = null!;
        public ICollection<OrderItemDto> Items { get; set; } = [];
        public decimal SubTotal { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;
    }
}
