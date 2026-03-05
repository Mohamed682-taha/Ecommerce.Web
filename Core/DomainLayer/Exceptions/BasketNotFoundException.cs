namespace DomainLayer.Exceptions
{
    public sealed class BasketNotFoundException(string Id) : NotFoundException($"Basket with id: {Id} is not found")
    {
    }
}
