using CafeFlow.Business.Services.Abstract;
using CafeFlow.Web.Models.Home;
using CafeFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CafeFlow.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public HomeController(
            ICategoryService categoryService,
            IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                Categories = await _categoryService
                    .GetActiveCategoriesAsync(),

                PopularProducts = await _productService
                    .GetPopularProductsAsync(6),

                FeaturedProducts = await _productService
                    .GetFeaturedProductsAsync(4)
            };

            return View(model);
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}