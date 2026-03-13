using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.BasketModels;
using DomainLayer.Models.OrderModels;
using Microsoft.Extensions.Configuration;
using Service.Specifications;
using Shared.DataTransferObjects.BasketModelsDto;
using Shared.DataTransferObjects.OrderModelsDto;
using Stripe;

namespace Service
{
    public class PaymentService(IConfiguration _configuration,IBasketRepository _basketRepository,IUnitOfWork _unitOfWork,IMapper _mapper) : IPaymentService
    {
        public async Task<CustomerBasketDto> CreateOrUpdatePaymentIntent(string BasketId)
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
            var mappedBasket = _mapper.Map<CustomerBasket,CustomerBasketDto>(basket);
            return mappedBasket;
        }

        public async Task<OrderDto> UpdatePaymentIntentToSucceddOrFailed(string PaymentIntentId,bool flag)
        {
            var spec = new OrderWithPaymentIntentIdSpec(PaymentIntentId);
            var repo = _unitOfWork.GetRepository<Order,int>();
            var order = await repo.GetEntityAsync(spec);
            order.Status = flag ? OrderStatus.PaymentRecieved : OrderStatus.PaymentFailed;
            repo.Update(order);
            await _unitOfWork.SaveChangesAsync();
            var mappedOrder = _mapper.Map<Order,OrderDto>(order);
            return mappedOrder;
        }
    }
}
