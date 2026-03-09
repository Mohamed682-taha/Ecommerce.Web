using DomainLayer.Models.ProductModels;

namespace DomainLayer.Models.OrderModels
{
    public class Order : BaseEntity<int>
    {
        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public Address Address { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;

        public decimal GetTotal() => SubTotal + DeliveryMethod.Cost;

    }
}
