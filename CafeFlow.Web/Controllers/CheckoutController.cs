using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CustomerDtos;
using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Enums;
using CafeFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace CafeFlow.Web.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync();

            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutViewModel
            {
                Cart = cart,

                OrderRequest = new CreateOrderDto
                {
                    OrderType = cart.OrderType,

                    Customer = cart.OrderType == (int)OrderType.DineIn
                        ? null
                        : new CreateCustomerDto(),

                    QrCode = cart.OrderType == (int)OrderType.DineIn
                        ? HttpContext.Session.GetString(
                            "CafeFlow_TableQrCode")
                        : null
                }
            };

            ViewBag.TableNumber = HttpContext.Session
                .GetInt32("CafeFlow_TableNumber");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            CheckoutViewModel model)
        {
            var cart = await _cartService.GetCartAsync();

            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            model.Cart = cart;

            var request = model.OrderRequest;

            // Sipariş türünü sunucudaki sepetten alıyoruz.
            request.OrderType = cart.OrderType;

            ModelState.Remove("OrderRequest.OrderType");

            ViewBag.TableNumber = HttpContext.Session
                .GetInt32("CafeFlow_TableNumber");

            // QR masa siparişi
            if (request.OrderType == (int)OrderType.DineIn)
            {
                request.Customer = null;

                request.DeliveryAddress = null;
                request.PickupTime = null;

                request.QrCode = HttpContext.Session
                    .GetString("CafeFlow_TableQrCode");

                if (string.IsNullOrWhiteSpace(request.QrCode))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Please scan your table QR code first.");
                }
            }
            else
            {
                request.QrCode = null;
            }

            // Online teslimat
            if (request.OrderType == (int)OrderType.Delivery)
            {
                request.PickupTime = null;
            }

            // Gel-Al siparişi
            if (request.OrderType == (int)OrderType.Pickup)
            {
                request.DeliveryAddress = null;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Gel-Al saatini Türkiye saatinden UTC'ye çeviriyoruz.
            if (request.OrderType == (int)OrderType.Pickup &&
                request.PickupTime.HasValue)
            {
                var turkeyTimeZone = TimeZoneInfo
                    .FindSystemTimeZoneById("Turkey Standard Time");

                var localPickupTime = DateTime.SpecifyKind(
                    request.PickupTime.Value,
                    DateTimeKind.Unspecified);

                request.PickupTime = TimeZoneInfo
                    .ConvertTimeToUtc(
                        localPickupTime,
                        turkeyTimeZone);
            }

            // Siparişi oluşturuyoruz.
            var result = await _orderService
                .CreateOrderAsync(request);

            if (!result.IsSuccess || result.Data == null)
            {
                if (!string.IsNullOrWhiteSpace(result.Message))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        result.Message);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error);
                }

                model.Cart = await _cartService.GetCartAsync();

                return View(model);
            }

            // Başarılı sipariş sonrasında masa bilgilerini temizle.
            HttpContext.Session.Remove("CafeFlow_TableQrCode");

            HttpContext.Session.Remove("CafeFlow_TableNumber");

            TempData["OrderNumber"] = result.Data.OrderNumber;

            TempData["TotalPrice"] = result.Data.TotalPrice
                .ToString("N2", new CultureInfo("tr-TR"));

            return RedirectToAction(nameof(Success));
        }

        [HttpGet]
        public IActionResult Success()
        {
            if (TempData["OrderNumber"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }
    }
}