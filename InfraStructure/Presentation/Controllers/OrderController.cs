using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.OrderModelsDto;
using System.Security.Claims;

namespace Presentation.Controllers
{
    public class OrderController(IServiceManager _serviceManager) : ApiBaseController
    {

        // POST : api/Order
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<OrderDto>> CreateOrder(OrderParameters orderParameters)
        {
            var BuyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await _serviceManager.orderService.CreateOrderAsync(BuyerEmail!,orderParameters.BasketId,orderParameters.DeliveryMethodId,orderParameters.ShippingAddress);
            return Ok(order);
        }

        // GET : /api/Order
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersForSpecificUser()
        {
            var BuyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _serviceManager.orderService.GetOrdersForSpecificUserAsync(BuyerEmail!);
            return Ok(orders);
        }
    }
}
