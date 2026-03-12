using DomainLayer.Models.OrderModels;

namespace Service.Specifications
{
    class OrderWithPaymentIntentIdSpec : BaseSpecifications<Order,int>
    {
        public OrderWithPaymentIntentIdSpec(string paymentIntentId) : base(o => o.PaymentIntentId == paymentIntentId)
        {

        }
    }
}
