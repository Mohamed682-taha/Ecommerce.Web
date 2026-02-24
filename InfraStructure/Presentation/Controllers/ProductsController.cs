using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObjects;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")] //BaseUrl/api/Products
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        //Get all products
        //GET : BaseUrl/api/Products
        //Functionality => get all products | get all products with a specific brandId and typeId | Sorting
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(int? brandId,int? typeId,ProductSortingOptions sortingOptions)
        {
            var products = await _serviceManager.productService.GetAllProductsAsync(brandId,typeId,sortingOptions);
            return Ok(products);
        }


        //Get product by id
        //GET : BaseUrl/api/Products/Id
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int Id)
        {
            var product = await _serviceManager.productService.GetProductByIdAsync(Id);
            return Ok(product);
        }

        //Get all brands
        //GET : BaseUrl/api/Products/brands
        [HttpGet("brands")]
        public ActionResult<IEnumerable<BrandDto>> GetBrands()
        {
            var brands = _serviceManager.productService.GetAllBrandsAsync();
            return Ok(brands);
        }

        //Get all types
        //GET : BaseUrl/api/Products/types
        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetTypes()
        {
            var types = await _serviceManager.productService.GetAllTypesAsync();
            return Ok(types);
        }
    }
}
