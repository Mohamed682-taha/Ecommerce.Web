namespace DomainLayer.Exceptions
{
    public class OrderNotFound(string message) : NotFoundException(message)
    {
    }
}
