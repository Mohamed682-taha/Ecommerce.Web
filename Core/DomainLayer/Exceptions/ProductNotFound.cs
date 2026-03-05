namespace DomainLayer.Exceptions
{
    public sealed class ProductNotFound(int id) : NotFoundException($"Proudct with Id:{id} is not found")
    {
    }
}
