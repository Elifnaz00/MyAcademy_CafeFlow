using CafeFlow.Business.Patterns.Decorator.Abstract;
using CafeFlow.Business.Patterns.Decorator.Concrete;
using CafeFlow.Business.Patterns.Decorator.Decorators;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.ProductDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Services.Concrete
{
    public class ProductPricingService : IProductPricingService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductSizeRepository _productSizeRepository;
        private readonly IProductOptionRepository _productOptionRepository;
        private readonly IValidator<AddToCartDto> _validator;

        public ProductPricingService(
            IProductRepository productRepository,
            IProductSizeRepository productSizeRepository,
            IProductOptionRepository productOptionRepository,
            IValidator<AddToCartDto> validator)
        {
            _productRepository = productRepository;
            _productSizeRepository = productSizeRepository;
            _productOptionRepository = productOptionRepository;
            _validator = validator;
        }

        public async Task<ResultDto<ProductPricingResultDto>>
            CalculatePriceAsync(AddToCartDto dto)
        {
            // 1. DTO doğrulaması
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<ProductPricingResultDto>
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            // 2. Ürün kontrolü
            var product = await _productRepository
                .GetProductWithDetailsAsync(dto.ProductId);

            if (product == null)
            {
                return Failure("Ürün bulunamadı veya satışa kapalı.");
            }

            // 3. Seçilen boyutun kontrolü
            var selectedSize = await _productSizeRepository
                .GetValidSizeAsync(
                    dto.ProductId,
                    dto.ProductSizeId);

            if (selectedSize == null)
            {
                return Failure("Geçersiz ürün boyutu.");
            }

            // 4. Ek malzemelerin kontrolü
            var selectedOptions = await _productOptionRepository
                .GetValidOptionsAsync(
                    dto.ProductId,
                    dto.ProductOptionIds);

            if (selectedOptions.Count != dto.ProductOptionIds.Count)
            {
                return Failure(
                    "Seçilen ek malzemelerden biri veya birkaçı geçersiz.");
            }

            // 5. Süt seçimi iş kuralı
            var milkCount = selectedOptions.Count(
                x => x.OptionType == ProductOptionType.Milk);

            if (milkCount > 1)
            {
                return Failure(
                    "Yalnızca bir süt türü seçebilirsiniz.");
            }

            // 6. Temel ürün nesnesinin oluşturulması
            IProductComponent component =
                new BaseProductComponent(
                    product.Name,
                    product.BasePrice);

            // 7. Boyut decorator'ının eklenmesi
            component = new SizeDecorator(
                component,
                selectedSize.SizeType.ToString(),
                selectedSize.AdditionalPrice);

            // 8. Ek malzeme decorator'larının eklenmesi
            foreach (var option in selectedOptions
                .OrderBy(x => x.OptionType)
                .ThenBy(x => x.Id))
            {
                component = option.OptionType switch
                {
                    ProductOptionType.ExtraShot =>
                        new ExtraShotDecorator(
                            component,
                            option.Name,
                            option.AdditionalPrice),

                    ProductOptionType.Milk =>
                        new MilkDecorator(
                            component,
                            option.Name,
                            option.AdditionalPrice),

                    ProductOptionType.Syrup =>
                        new SyrupDecorator(
                            component,
                            option.Name,
                            option.AdditionalPrice),

                    ProductOptionType.Topping =>
                        new ToppingDecorator(
                            component,
                            option.Name,
                            option.AdditionalPrice),

                    _ => throw new InvalidOperationException(
                        "Desteklenmeyen ek malzeme türü.")
                };
            }

            // 9. Decorator zincirinden birim fiyatın alınması
            decimal unitPrice = component.GetPrice();

            decimal lineTotal = unitPrice * dto.Quantity;

            // 10. Fiyat sonucunun hazırlanması
            var result = new ProductPricingResultDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ImageUrl = product.ImageUrl,

                CustomizedDescription = component.GetDescription(),

                ProductSizeId = selectedSize.Id,
                SizeType = (int)selectedSize.SizeType,
                SizeName = selectedSize.SizeType.ToString(),

                Quantity = dto.Quantity,

                BasePrice = product.BasePrice,
                SizeAdditionalPrice = selectedSize.AdditionalPrice,

                OptionsTotalPrice = selectedOptions.Sum(
                    x => x.AdditionalPrice),

                UnitPrice = unitPrice,
                LineTotal = lineTotal,

                Options = selectedOptions
                    .OrderBy(x => x.OptionType)
                    .ThenBy(x => x.Id)
                    .Select(x => new CartItemOptionDto
                    {
                        ProductOptionId = x.Id,
                        OptionName = x.Name,
                        OptionType = (int)x.OptionType,
                        AdditionalPrice = x.AdditionalPrice
                    })
                    .ToList()
            };

            return new ResultDto<ProductPricingResultDto>
            {
                IsSuccess = true,
                Message = "Fiyat başarıyla hesaplandı.",
                Data = result
            };
        }

        private static ResultDto<ProductPricingResultDto>
            Failure(string message)
        {
            return new ResultDto<ProductPricingResultDto>
            {
                IsSuccess = false,
                Message = message
            };
        }
    }
}
