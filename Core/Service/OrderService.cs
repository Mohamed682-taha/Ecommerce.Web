using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.OrderModels;
using DomainLayer.Models.ProductModels;
using Service.Specifications;
using ServiceAbstraction;
using Shared.DataTransferObjects.OrderModelsDto;

namespace Service
{
    public class OrderService(
        IBasketRepository basketRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPaymentService _paymentService
        ) : IOrderService
    {
        private readonly IBasketRepository _basketRepository = basketRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<OrderDto?> CreateOrderAsync(string BuyerEmail,string BasketId,int DeliveryMethodId,AddressOrderDto ShippingAddress)
        {
            //Get basket from basketrepo
            var basket = await _basketRepository.GetBasketAsync(BasketId);

            //Get selected items at basket from productrepo
            var orderItems = new List<OrderItem>();
            if ( basket?.Items.Count > 0 )
            {
                foreach ( var item in basket.Items )
                {
                    var product = await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(item.Id);
                    var orderItem = new OrderItem(item.Id,product.Name,product.PictureUrl,item.Quantity,product.Price);
                    orderItems.Add(orderItem);
                }
            }

            //calculate subtotal
            var subTotal = orderItems.Sum(o => o.Price * o.Quantity);

            //Get deliverymethod from delivermethodrepo
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(DeliveryMethodId);

            var mappedAddress = _mapper.Map<AddressOrderDto,Address>(ShippingAddress);

            var spec = new OrderWithPaymentIntentIdSpec(basket.PaymentIntentId);
            var existingOrder = await _unitOfWork.GetRepository<Order,int>().GetEntityAsync(spec);
            if ( existingOrder is not null )
            {
                _unitOfWork.GetRepository<Order,int>().Remove(existingOrder);
                await _paymentService.CreateOrUpdatePaymentIntent(BasketId);
            }

            var order = new Order(BuyerEmail,mappedAddress,deliveryMethod!,orderItems,subTotal,basket.PaymentIntentId);

            await _unitOfWork.GetRepository<Order,int>().AddAsync(order);
            var result = await _unitOfWork.SaveChangesAsync();

            if ( result <= 0 )
                throw new BadRequestException("Failed To Create Order");

            var mappedOrder = _mapper.Map<Order,OrderDto>(order);
            return mappedOrder;
        }

        public async Task<OrderDto> GetOrderByIdForSpecificUserAsync(string BuyerEamil,int OrderId)
        {
            var spec = new OrderSpecification(BuyerEamil,OrderId);
            var order = await _unitOfWork.GetRepository<Order,int>().GetEntityAsync(spec);
            var mappedOrder = _mapper.Map<Order,OrderDto>(order);
            if ( order is null )
                throw new OrderNotFound(OrderId);
            return mappedOrder;
        }

        public async Task<IReadOnlyList<OrderDto>> GetOrdersForSpecificUserAsync(string BuyerEmail)
        {
            var spec = new OrderSpecification(BuyerEmail);
            var orders = await _unitOfWork.GetRepository<Order,int>().GetAllAsync(spec);
            if ( orders is null )
                throw new OrderNotFound("No Orders For This User");
            var mappedOrder = _mapper.Map<IReadOnlyList<Order>,IReadOnlyList<OrderDto>>(orders);
            return mappedOrder;
        }

        public async Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethods()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();
            var dto = _mapper.Map<IReadOnlyList<DeliveryMethod>,IReadOnlyList<DeliveryMethodDto>>(deliveryMethods);
            return dto;
        }
    }
}
