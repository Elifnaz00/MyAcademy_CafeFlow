using CafeFlow.Business.Abstractions;
using CafeFlow.Business.Patterns.Strategy.Resolvers;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;

namespace CafeFlow.Business.Services.Concrete
{
    public class CartService : ICartService
    {
        private readonly ICartStorage _cartStorage;
        private readonly IProductPricingService _productPricingService;
        private readonly IOrderPricingStrategyResolver _strategyResolver;

        private readonly IValidator<UpdateCartItemQuantityDto> _quantityValidator;
        private readonly IValidator<RemoveCartItemDto> _removeValidator;
        private readonly IValidator<UpdateCartOrderTypeDto> _orderTypeValidator;

        public CartService(
            ICartStorage cartStorage,
            IProductPricingService productPricingService,
            IOrderPricingStrategyResolver strategyResolver,
            IValidator<UpdateCartItemQuantityDto> quantityValidator,
            IValidator<RemoveCartItemDto> removeValidator,
            IValidator<UpdateCartOrderTypeDto> orderTypeValidator)
        {
            _cartStorage = cartStorage;
            _productPricingService = productPricingService;
            _strategyResolver = strategyResolver;
            _quantityValidator = quantityValidator;
            _removeValidator = removeValidator;
            _orderTypeValidator = orderTypeValidator;
        }

        public async Task<CartDto> GetCartAsync()
        {
            var cart = await _cartStorage.GetCartAsync();

            CalculateCartTotals(cart);

            return cart;
        }

        public async Task<ResultDto<CartDto>> AddToCartAsync(
            AddToCartDto dto)
        {
            var pricingResult =
                await _productPricingService.CalculatePriceAsync(dto);

            if (!pricingResult.IsSuccess || pricingResult.Data == null)
            {
                return new ResultDto<CartDto>
                {
                    IsSuccess = false,
                    Message = pricingResult.Message,
                    Errors = pricingResult.Errors
                };
            }

            var pricing = pricingResult.Data;
            var cart = await _cartStorage.GetCartAsync();

            var normalizedNote = string.IsNullOrWhiteSpace(dto.Note)
                ? null
                : dto.Note.Trim();

            var existingItem = cart.Items.FirstOrDefault(item =>
                item.ProductId == dto.ProductId &&
                item.ProductSizeId == dto.ProductSizeId &&
                item.Note == normalizedNote &&
                item.Options
                    .Select(x => x.ProductOptionId)
                    .OrderBy(x => x)
                    .SequenceEqual(
                        dto.ProductOptionIds.OrderBy(x => x)));

            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + dto.Quantity;

                if (newQuantity > 20)
                {
                    return Failure(
                        "Bir sepet satırında en fazla 20 ürün bulunabilir.");
                }

                existingItem.Quantity = newQuantity;
                existingItem.ProductName = pricing.ProductName;
                existingItem.ImageUrl = pricing.ImageUrl;
                existingItem.SizeType = pricing.SizeType;
                existingItem.SizeName = pricing.SizeName;
                existingItem.BasePrice = pricing.BasePrice;
                existingItem.SizeAdditionalPrice =
                    pricing.SizeAdditionalPrice;
                existingItem.OptionsTotalPrice =
                    pricing.OptionsTotalPrice;
                existingItem.UnitPrice = pricing.UnitPrice;
                existingItem.Options = pricing.Options;

                existingItem.LineTotal =
                    existingItem.UnitPrice * existingItem.Quantity;
            }
            else
            {
                var cartItem = new CartItemDto
                {
                    CartItemId = Guid.NewGuid(),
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
                    Note = normalizedNote,
                    Options = pricing.Options
                };

                cart.Items.Add(cartItem);
            }

            CalculateCartTotals(cart);

            await _cartStorage.SaveCartAsync(cart);

            return Success(cart, "Ürün sepete eklendi.");
        }

        public async Task<ResultDto<CartDto>> UpdateQuantityAsync(
            UpdateCartItemQuantityDto dto)
        {
            var validationResult =
                await _quantityValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<CartDto>
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var cart = await _cartStorage.GetCartAsync();

            var item = cart.Items.FirstOrDefault(
                x => x.CartItemId == dto.CartItemId);

            if (item == null)
                return Failure("Sepet ürünü bulunamadı.");

            var pricingResult =
                await _productPricingService.CalculatePriceAsync(
                    new AddToCartDto
                    {
                        ProductId = item.ProductId,
                        ProductSizeId = item.ProductSizeId,
                        ProductOptionIds = item.Options
                            .Select(x => x.ProductOptionId)
                            .ToList(),
                        Quantity = dto.Quantity,
                        Note = item.Note
                    });

            if (!pricingResult.IsSuccess || pricingResult.Data == null)
            {
                return new ResultDto<CartDto>
                {
                    IsSuccess = false,
                    Message = pricingResult.Message,
                    Errors = pricingResult.Errors
                };
            }

            var pricing = pricingResult.Data;

            item.Quantity = pricing.Quantity;
            item.ProductName = pricing.ProductName;
            item.ImageUrl = pricing.ImageUrl;
            item.SizeType = pricing.SizeType;
            item.SizeName = pricing.SizeName;
            item.BasePrice = pricing.BasePrice;
            item.SizeAdditionalPrice = pricing.SizeAdditionalPrice;
            item.OptionsTotalPrice = pricing.OptionsTotalPrice;
            item.UnitPrice = pricing.UnitPrice;
            item.LineTotal = pricing.LineTotal;
            item.Options = pricing.Options;

            CalculateCartTotals(cart);

            await _cartStorage.SaveCartAsync(cart);

            return Success(cart, "Ürün adedi güncellendi.");
        }

        public async Task<ResultDto<CartDto>> RemoveItemAsync(
            RemoveCartItemDto dto)
        {
            var validationResult =
                await _removeValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<CartDto>
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var cart = await _cartStorage.GetCartAsync();

            var item = cart.Items.FirstOrDefault(
                x => x.CartItemId == dto.CartItemId);

            if (item == null)
                return Failure("Sepet ürünü bulunamadı.");

            cart.Items.Remove(item);

            CalculateCartTotals(cart);

            await _cartStorage.SaveCartAsync(cart);

            return Success(cart, "Ürün sepetten kaldırıldı.");
        }

        public async Task<ResultDto<CartDto>> UpdateOrderTypeAsync(
            UpdateCartOrderTypeDto dto)
        {
            var validationResult =
                await _orderTypeValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<CartDto>
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var cart = await _cartStorage.GetCartAsync();

            cart.OrderType = dto.OrderType;

            if (cart.OrderType != (int)OrderType.DineIn)
            {
                cart.TableId = null;
                cart.TableNumber = null;
            }

            CalculateCartTotals(cart);

            await _cartStorage.SaveCartAsync(cart);

            return Success(cart, "Sipariş türü güncellendi.");
        }

        public async Task ClearCartAsync()
        {
            await _cartStorage.ClearCartAsync();
        }

        private void CalculateCartTotals(CartDto cart)
        {
            cart.TotalItemCount =
                cart.Items.Sum(x => x.Quantity);

            cart.SubTotal =
                cart.Items.Sum(x => x.LineTotal);

            var strategy = _strategyResolver.Resolve(
                (OrderType)cart.OrderType);

            cart.DeliveryFee =
                strategy.CalculateDeliveryFee(cart.SubTotal);

            cart.TotalPrice =
                cart.SubTotal + cart.DeliveryFee;
        }

        private static ResultDto<CartDto> Success(
            CartDto cart, string message)
        {
            return new ResultDto<CartDto>
            {
                IsSuccess = true,
                Message = message,
                Data = cart
            };
        }

        private static ResultDto<CartDto> Failure(string message)
        {
            return new ResultDto<CartDto>
            {
                IsSuccess = false,
                Message = message
            };
        }
    }
}