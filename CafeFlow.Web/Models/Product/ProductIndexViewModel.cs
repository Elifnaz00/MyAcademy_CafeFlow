using CafeFlow.Dto.CategoryDtos;
using CafeFlow.Dto.ProductDtos;

namespace CafeFlow.Web.Models.Product
{
    public class ProductIndexViewModel
    {
        public List<CategoryMenuDto> Categories { get; set; } = new();

        public List<ProductListDto> Products { get; set; } = new();

        public int? SelectedCategoryId { get; set; }

        public string? SearchTerm { get; set; }

        public int TotalProductCount { get; set; }
    }
}