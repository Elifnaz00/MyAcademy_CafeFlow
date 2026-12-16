using CafeFlow.Business.Services.Abstract;
using CafeFlow.Web.Models.Product;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? categoryId,
            string? searchTerm)
        {
            var categories = await _categoryService
                .GetActiveCategoriesAsync();

            var products = await _productService
                .GetMenuProductsAsync(categoryId, searchTerm);

            var model = new ProductIndexViewModel
            {
                Categories = categories,
                Products = products,
                SelectedCategoryId = categoryId,
                SearchTerm = searchTerm,
                TotalProductCount = products.Count
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            if (id <= 0)
                return NotFound();

            var result = await _productService
                .GetProductDetailAsync(id);

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            return View(result.Data);
        }
    }
}