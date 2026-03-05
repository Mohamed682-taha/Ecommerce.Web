namespace DomainLayer.Models.ProductModels
{
    public class BaseEntity<Tkey>
    {
        public Tkey Id { get; set; }
    }
}
