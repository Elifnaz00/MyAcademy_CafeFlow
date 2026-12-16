using CafeFlow.Business.Services.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.ProductDtos;
using CafeFlow.Dto.ProductSizeDtos;
using CafeFlow.Dto.ProductOptionDtos;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Mapster;

namespace CafeFlow.Business.Services.Concrete
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository
            _productRepository;

        public ProductService(
            IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductListDto>>
            GetMenuProductsAsync(
                int? categoryId = null,
                string? searchTerm = null)
        {
            var products = await _productRepository
                .GetMenuProductsAsync(
                    categoryId, searchTerm);

            return products
                .Select(MapToProductListDto)
                .ToList();
        }

        public async Task<List<ProductListDto>>
            GetPopularProductsAsync(int count = 6)
        {
            var products = await _productRepository
                .GetPopularProductsAsync(count);

            return products
                .Select(MapToProductListDto)
                .ToList();
        }

        public async Task<List<ProductListDto>>
            GetFeaturedProductsAsync(int count = 4)
        {
            var products = await _productRepository
                .GetFeaturedProductsAsync(count);

            return products
                .Select(MapToProductListDto)
                .ToList();
        }

        public async Task<ResultDto<ProductDetailDto>>
            GetProductDetailAsync(int id)
        {
            var product = await _productRepository
                .GetProductWithDetailsAsync(id);

            if (product == null)
            {
                return new ResultDto<ProductDetailDto>
                {
                    IsSuccess = false,
                    Message = "Ürün bulunamadı veya satışa açık değil."
                };
            }

            var defaultSize = product.ProductSizes
                .FirstOrDefault(x =>
                    x.IsDefault && x.IsActive);

            if (defaultSize == null)
            {
                return new ResultDto<ProductDetailDto>
                {
                    IsSuccess = false,
                    Message = "Ürünün varsayılan boyutu bulunamadı."
                };
            }

            var dto = product.Adapt<ProductDetailDto>();

            dto.CategoryName = product.Category.Name;

            dto.DefaultSizeId = defaultSize.Id;

            dto.DefaultSizePrice =
                product.BasePrice +
                defaultSize.AdditionalPrice;

            dto.Sizes = product.ProductSizes
                .Where(x => x.IsActive)
                .OrderBy(x => x.SizeType)
                .Select(size => new ProductSizeDto
                {
                    Id = size.Id,
                    SizeType = (int)size.SizeType,
                    SizeName = size.SizeType.ToString(),
                    AdditionalPrice = size.AdditionalPrice,
                    TotalPrice = product.BasePrice +
                                 size.AdditionalPrice,
                    IsDefault = size.IsDefault
                })
                .ToList();

            dto.OptionGroups = product.ProductOptions
                .Where(x => x.IsActive)
                .GroupBy(x => x.OptionType)
                .OrderBy(x => x.Key)
                .Select(group => new ProductOptionGroupDto
                {
                    OptionType = (int)group.Key,

                    OptionTypeName = group.Key.ToString(),

                    AllowMultipleSelection =
                        group.Key != ProductOptionType.Milk,

                    Options = group
                        .OrderBy(x => x.Name)
                        .Select(option =>
                            new ProductOptionDto
                            {
                                Id = option.Id,
                                Name = option.Name,
                                OptionType =
                                    (int)option.OptionType,
                                OptionTypeName =
                                    option.OptionType.ToString(),
                                AdditionalPrice =
                                    option.AdditionalPrice
                            })
                        .ToList()
                })
                .ToList();

            return new ResultDto<ProductDetailDto>
            {
                IsSuccess = true,
                Data = dto
            };
        }

        private ProductListDto MapToProductListDto(
            Product product)
        {
            var dto = product.Adapt<ProductListDto>();

            dto.CategoryName = product.Category.Name;

            var activeSizes = product.ProductSizes
                .Where(x => x.IsActive)
                .ToList();

            var defaultSize = activeSizes
                .FirstOrDefault(x => x.IsDefault);

            dto.StartingPrice = product.BasePrice +
                (activeSizes.Count > 0
                    ? activeSizes.Min(x => x.AdditionalPrice)
                    : 0);

            dto.DefaultSizePrice = product.BasePrice +
                (defaultSize?.AdditionalPrice ?? 0);

            dto.IsAvailable = product.IsAvailable &&
                              defaultSize != null;

            return dto;
        }
    }
}