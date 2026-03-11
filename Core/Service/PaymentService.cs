using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.BasketModels;
using DomainLayer.Models.OrderModels;
using DomainLayer.Models.ProductModels;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace Service
{
    public class PaymentService(IConfiguration _configuration,IBasketRepository _basketRepository,IUnitOfWork _unitOfWork) : IPaymentService
    {
        public async Task<CustomerBasket> CreateOrUpdatePaymentIntent(string BasketId)
        {
            // Amount = subtotal => (Price * Quatntity) + DM.Cost
            StripeConfiguration.ApiKey = _configuration["StripeSettings:Secretkey"];

            var basket = await _basketRepository.GetBasketAsync(BasketId);
            if ( basket is null )
                throw new BasketNotFoundException(BasketId);

            if ( basket.Items.Count > 0 )
            {
                foreach ( var item in basket.Items )
                {
                    var product = await _unitOfWork.GetRepository<DomainLayer.Models.ProductModels.Product,int>().GetByIdAsync(item.Id);
                    if ( item.Price != product!.Price )
                        item.Price = product!.Price;
                }
            }

            var shippingCost = 0M;
            if ( basket.DeliveryMethodId.HasValue )
            {
                var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(basket.DeliveryMethodId.Value);
                shippingCost = deliveryMethod!.Cost;
            }

            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);

            var service = new PaymentIntentService();
            if ( string.IsNullOrEmpty(basket.PaymentIntentId) )
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = (long)subTotal * 100 + (long)shippingCost * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "card" }
                };
                var paymentIntent = await service.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)subTotal * 100 + (long)shippingCost * 100
                };
                var paymentIntent = await service.UpdateAsync(basket.PaymentIntentId,options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            await _basketRepository.CreateOrUpdateBasketAsync(basket);
            return basket;
        }
    }
}
