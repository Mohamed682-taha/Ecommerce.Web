using DomainLayer.Models.OrderModels;

namespace Service.Specifications
{
    class OrderSpecification : BaseSpecifications<Order,int>
    {
        public OrderSpecification(string buyerEmail) : base(o => o.BuyerEmail == buyerEmail)
        {
            AddIncludes(o => o.DeliveryMethod);
            AddIncludes(o => o.Items);
            AddOrderByDesc(o => o.OrderDate);
        }

        public OrderSpecification(string buyerEmail,int orderId) : base(o => o.BuyerEmail == buyerEmail && o.Id == orderId)
        {
            AddIncludes(o => o.DeliveryMethod);
            AddIncludes(o => o.Items);
        }

    }
}
