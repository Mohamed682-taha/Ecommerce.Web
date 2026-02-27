namespace DomainLayer.Exceptions
{
    public class ProductNotFound(int id) : NotFoundException($"Proudct with Id:{id} is not found")
    {
    }
}
