namespace Shared
{
    public class ProductQueryParams
    {
        public int? brandId { get; set; }
        public int? typeId { get; set; }
        public ProductSortingOptions sortingOptions { get; set; }
        public string? searchValue { get; set; }
    }
}
