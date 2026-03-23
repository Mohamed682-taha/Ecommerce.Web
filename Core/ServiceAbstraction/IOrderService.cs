using Shared.DataTransferObjects.OrderModelsDto;

namespace ServiceAbstraction
{
    public interface IOrderService
    {
        Task<OrderDto?> CreateOrderAsync(string BuyerEmail,string BasketId,int DeliveryMethodId,AddressOrderDto ShippingAddress);
        Task<IReadOnlyList<OrderDto>> GetOrdersForSpecificUserAsync(string BuyerEmail);
        Task<OrderDto> GetOrderByIdForSpecificUserAsync(string BuyerEamil,int OrderId);
        Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethods();
    }
}
