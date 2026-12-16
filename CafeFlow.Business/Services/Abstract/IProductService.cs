using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.ProductDtos;

namespace CafeFlow.Business.Services.Abstract
{
    public interface IProductService
    {
        Task<List<ProductListDto>> GetMenuProductsAsync(
            int? categoryId = null,
            string? searchTerm = null);

        Task<List<ProductListDto>> GetPopularProductsAsync(
            int count = 6);

        Task<List<ProductListDto>> GetFeaturedProductsAsync(
            int count = 4);

        Task<ResultDto<ProductDetailDto>>
            GetProductDetailAsync(int id);
    }
}