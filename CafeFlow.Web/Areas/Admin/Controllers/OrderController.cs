using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(
            IOrderService orderService,
            UserManager<AppUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? status = null,
            int? orderType = null)
        {
            if (status.HasValue &&
                !Enum.IsDefined(typeof(OrderStatus), status.Value))
            {
                return BadRequest();
            }

            if (orderType.HasValue &&
                !Enum.IsDefined(typeof(OrderType), orderType.Value))
            {
                return BadRequest();
            }

            var orders = await _orderService
                .GetOrdersAsync(status, orderType);

            ViewBag.SelectedStatus = status;
            ViewBag.SelectedOrderType = orderType;

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var result = await _orderService
                .GetOrderDetailAsync(id);

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            UpdateOrderStatusDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Invalid order status information.";

                return RedirectToAction(
                    nameof(Detail),
                    new { id = dto.OrderId });
            }

            var userId = _userManager.GetUserId(User);

            if (!Guid.TryParse(userId, out var adminId))
                return Forbid();

            var result = await _orderService
                .UpdateOrderStatusAsync(dto, adminId);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] =
                    "Order status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    result.Message + " " +
                    string.Join(" ", result.Errors);
            }

            return RedirectToAction(
                nameof(Detail),
                new { id = dto.OrderId });
        }
    }
}