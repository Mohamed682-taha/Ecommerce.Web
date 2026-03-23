using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModelsDto;
using Stripe;

namespace Presentation.Controllers
{
    public class PaymentController(IServiceManager _serviceManager) : ApiBaseController
    {
        //private const string endpointSecret = "whsec_84ecebbf9f3eabc31ba68893112da1b9485de77cb218ebd84e7ff028f6436601"
        private const string endpointSecret = "whsec_84ecebbf9f3eabc31ba68893112da1b9485de77cb218ebd84e7ff028f6436601";

        // POST : BaseUrl/api/Payment?basketId
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _serviceManager.paymentService.CreateOrUpdatePaymentIntent(basketId);
            return Ok(basket);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebHook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            try
            {
                //Listener
                var stripeEvent = EventUtility.ParseEvent(json);

                var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                if ( stripeEvent.Type == EventTypes.PaymentIntentSucceeded )
                {
                    await _serviceManager.paymentService.UpdatePaymentIntentToSucceddOrFailed(paymentIntent.Id,true);
                }
                else if ( stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed )
                {
                    await _serviceManager.paymentService.UpdatePaymentIntentToSucceddOrFailed(paymentIntent.Id,false);
                }

                return Ok();
            }
            catch ( StripeException e )
            {
                return BadRequest();
            }
        }

    }
}
