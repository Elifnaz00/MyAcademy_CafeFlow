using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Business.Patterns.Strategy.Resolvers;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class PriceValidationHandler : OrderValidationHandler
    {
        private readonly IProductPricingService _productPricingService;

        private readonly IOrderPricingStrategyResolver _strategyResolver;

        public PriceValidationHandler(
            IProductPricingService productPricingService,
            IOrderPricingStrategyResolver strategyResolver)
        {
            _productPricingService = productPricingService;
            _strategyResolver = strategyResolver;
        }

        protected override async Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            context.ValidatedCart = null;

            var validatedCart = new CartDto
            {
                OrderType = context.OrderRequest.OrderType,
                TableId = context.ValidatedTableId,
                TableNumber = context.ValidatedTableNumber
            };

            bool priceChanged = false;

            foreach (var item in context.Cart.Items)
            {
                var pricingRequest = new AddToCartDto
                {
                    ProductId = item.ProductId,
                    ProductSizeId = item.ProductSizeId,
                    Quantity = item.Quantity,
                    Note = item.Note,

                    ProductOptionIds = item.Options
                        .Select(x => x.ProductOptionId)
                        .ToList()
                };

                var pricingResult =
                    await _productPricingService
                        .CalculatePriceAsync(pricingRequest);

                if (!pricingResult.IsSuccess ||
                    pricingResult.Data == null)
                {
                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = $"{item.ProductName} doğrulanamadı.",
                        Errors = pricingResult.Errors
                    };
                }

                var pricing = pricingResult.Data;

                if (item.UnitPrice != pricing.UnitPrice ||
                    item.LineTotal != pricing.LineTotal)
                {
                    priceChanged = true;
                }

                validatedCart.Items.Add(new CartItemDto
                {
                    CartItemId = item.CartItemId,
                    ProductId = pricing.ProductId,
                    ProductName = pricing.ProductName,
                    ImageUrl = pricing.ImageUrl,

                    ProductSizeId = pricing.ProductSizeId,
                    SizeType = pricing.SizeType,
                    SizeName = pricing.SizeName,

                    Quantity = pricing.Quantity,
                    BasePrice = pricing.BasePrice,
                    SizeAdditionalPrice = pricing.SizeAdditionalPrice,
                    OptionsTotalPrice = pricing.OptionsTotalPrice,

                    UnitPrice = pricing.UnitPrice,
                    LineTotal = pricing.LineTotal,

                    Note = item.Note,
                    Options = pricing.Options
                });
            }

            validatedCart.TotalItemCount =
                validatedCart.Items.Sum(x => x.Quantity);

            validatedCart.SubTotal =
                validatedCart.Items.Sum(x => x.LineTotal);

            var orderType =
                (OrderType)validatedCart.OrderType;

            var strategy = _strategyResolver.Resolve(orderType);

            validatedCart.DeliveryFee =
                strategy.CalculateDeliveryFee(
                    validatedCart.SubTotal);

            validatedCart.TotalPrice =
                validatedCart.SubTotal +
                validatedCart.DeliveryFee;

            context.ValidatedCart = validatedCart;

            if (priceChanged ||
                context.Cart.SubTotal != validatedCart.SubTotal ||
                context.Cart.DeliveryFee != validatedCart.DeliveryFee ||
                context.Cart.TotalPrice != validatedCart.TotalPrice)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Sepetinizdeki fiyatlar değişti. Güncel fiyatları kontrol ediniz."
                };
            }

            return new ResultDto
            {
                IsSuccess = true
            };
        }
    }
}
