using AutoMapper;
using DomainLayer.Interfaces;
using ServiceAbstraction;

namespace Service
{
    public class ServiceManager(IUnitOfWork _unitOfWork,IBasketRepository _basketRepository,IMapper _mapper) : IServiceManager
    {
        private readonly Lazy<IProductService> _productSerivce = new Lazy<IProductService>(() => new ProductService(_unitOfWork,_mapper));
        public IProductService productService => _productSerivce.Value;

        private readonly Lazy<IBasketService> _basketService = new Lazy<IBasketService>(() => new BasketService(_basketRepository,_mapper));
        public IBasketService basketService => _basketService.Value;

        private readonly Lazy<IOrderService> _orderService = new Lazy<IOrderService>(() => new OrderService(_basketRepository,_unitOfWork,_mapper));
        public IOrderService orderService => _orderService.Value;
    }
}
