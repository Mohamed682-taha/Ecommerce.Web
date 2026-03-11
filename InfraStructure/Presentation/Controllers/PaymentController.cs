using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModelsDto;

namespace Presentation.Controllers
{
    public class PaymentController(IServiceManager _serviceManager) : ApiBaseController
    {
        // POST : BaseUrl/api/Payment?basketId
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _serviceManager.paymentService.CreateOrUpdatePaymentIntent(basketId);
            return Ok(basket);
        }
    }
}
