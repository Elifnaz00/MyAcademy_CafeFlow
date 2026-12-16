using CafeFlow.Dto.CategoryDtos;
using CafeFlow.Dto.ProductDtos;

namespace CafeFlow.Web.Models.Home
{
    public class HomeIndexViewModel
    {
        public List<CategoryMenuDto> Categories { get; set; } = new();

        public List<ProductListDto> PopularProducts { get; set; } = new();

        public List<ProductListDto> FeaturedProducts { get; set; } = new();
    }
}