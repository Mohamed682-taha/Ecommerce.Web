namespace ServiceAbstraction
{
    public interface IServiceManager
    {
        IProductService productService { get; }
        IBasketService basketService { get; }
    }
}
