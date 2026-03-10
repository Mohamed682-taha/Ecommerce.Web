namespace DomainLayer.Exceptions
{
    public class OrderNotFound : NotFoundException
    {
        public OrderNotFound(string message) : base(message)
        {

        }
        public OrderNotFound(int Id) : base($"No Order Was Found With Id: {Id}")
        {

        }
    }

}
