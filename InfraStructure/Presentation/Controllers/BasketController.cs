using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModelsDto;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketController(IServiceManager _serviceManager) : ControllerBase
    {
        // GET: BaseUrl/api/Basket?Id=Basket01
        [HttpGet]
        public async Task<IActionResult> GetBasket(string Id)
        {
            var basket = await _serviceManager.basketService.GetBasketAsync(Id);
            return Ok(basket);
        }

        // POST: BaseUrl/api/Basket
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateBasket(CustomerBasketDto basketDto)
        {
            var created = await _serviceManager.basketService.CreateOrUpdateBasketAsync(basketDto);
            return Ok(created);
        }

        // DELETE: BaseUrl/api/Basket?Id=Basket01
        [HttpDelete]
        public async Task<IActionResult> DeleteBasket(string Id)
        {
            var deleted = await _serviceManager.basketService.DeleteBasketAsync(Id);
            return Ok(deleted);
        }

    }
}
