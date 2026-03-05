using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.BasketModelsDto
{
    public class BasketItemDto
    {
        public int Id { get; set; }
        [Display(Name = "Product Name")]
        public string Name { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        [Range(1,double.MaxValue)]
        public decimal Price { get; set; }
        [Range(1,100)]
        public int Quantity { get; set; }
    }
}
