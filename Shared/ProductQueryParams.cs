namespace Shared
{
    public class ProductQueryParams
    {
        private const int DefaultPageSize = 1;
        private const int MaxPageSize = 10;
        public int? brandId { get; set; }
        public int? typeId { get; set; }
        public ProductSortingOptions sortingOptions { get; set; }
        public string? searchValue { get; set; }

        private int pageSize = DefaultPageSize;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxPageSize ? MaxPageSize : value; }
        }

        public int PageIndex { get; set; } = 1;

    }
}
