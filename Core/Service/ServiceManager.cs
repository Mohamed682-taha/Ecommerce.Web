using AutoMapper;
using DomainLayer.Interfaces;
using ServiceAbstraction;

namespace Service
{
    public class ServiceManager(IUnitOfWork _unitOfWork,IMapper _mapper) : IServiceManager
    {
        private readonly Lazy<IProductService> _productSerivce = new Lazy<IProductService>(() => new ProductService(_unitOfWork,_mapper));
        public IProductService productService => _productSerivce.Value;;
    }
}
