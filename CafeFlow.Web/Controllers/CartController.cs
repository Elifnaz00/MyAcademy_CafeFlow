using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CartDtos;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync();

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    isSuccess = false,
                    message = "Geçersiz ürün bilgileri."
                });

            var result = await _cartService.AddToCartAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(
            UpdateCartItemQuantityDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    isSuccess = false,
                    message = "Geçersiz adet bilgisi."
                });

            var result = await _cartService.UpdateQuantityAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(
            RemoveCartItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    isSuccess = false,
                    message = "Geçersiz sepet ürünü."
                });

            var result = await _cartService.RemoveItemAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderType(
            UpdateCartOrderTypeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    isSuccess = false,
                    message = "Geçersiz sipariş türü."
                });

            var result = await _cartService.UpdateOrderTypeAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync();

            return Ok(new
            {
                isSuccess = true,
                message = "Sepet temizlendi."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var cart = await _cartService.GetCartAsync();

            return Ok(new
            {
                count = cart.TotalItemCount
            });
        }
    }
}