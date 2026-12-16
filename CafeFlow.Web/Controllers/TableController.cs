using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CartDtos;
using CafeFlow.Entities.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Controllers
{
    public class TableController : Controller
    {
        private readonly ITableService _tableService;
        private readonly ICartService _cartService;

        public TableController(
            ITableService tableService,
            ICartService cartService)
        {
            _tableService = tableService;
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> Scan(string? qrCode)
        {
            var validationResult = await _tableService
                .ValidateQrCodeAsync(qrCode);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Message);
            }

            var cartResult = await _cartService
                .UpdateOrderTypeAsync(new UpdateCartOrderTypeDto
                {
                    OrderType = (int)OrderType.DineIn
                });

            if (!cartResult.IsSuccess)
            {
                return BadRequest(cartResult.Message);
            }

            HttpContext.Session.SetString(
                "CafeFlow_TableQrCode",
                qrCode!.Trim());

            HttpContext.Session.SetInt32(
                "CafeFlow_TableNumber",
                validationResult.TableNumber!.Value);

            return RedirectToAction("Index", "Product");
        }
    }
}