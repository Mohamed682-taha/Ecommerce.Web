using DomainLayer.Interfaces;
using DomainLayer.Models.OrderModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.OrderModelsDto;
using System.Security.Claims;

namespace Presentation.Controllers
{
    public class OrderController(IServiceManager _serviceManager,IUnitOfWork _unitOfWork) : ApiBaseController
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

        // GET : /api/Order/Id
        [HttpGet("{Id:int}")]
        [Authorize]
        public async Task<ActionResult<OrderDto>> GetOrderByIdForSpecificUser(int Id)
        {
            var BuyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await _serviceManager.orderService.GetOrderByIdForSpecificUserAsync(BuyerEmail!,Id);
            return Ok(order);
        }

        // GET : api/Order/DeliveryMethods
        [HttpGet("DeliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();
            return Ok(deliveryMethods);
        }
    }
}
