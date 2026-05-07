using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Versecraft.Models;
using Versecraft.Services;
using Versecraft.ViewModels;

namespace Versecraft.Controllers
{
    [Authorize(Roles = "User")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;

        public OrdersController(IOrderService orderService, ICartService cartService)
        {
            _orderService = orderService;
            _cartService = cartService;
        }

        // ── MY ORDERS ──────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var orders = await _orderService.GetUserOrdersAsync(userId);
            return View(orders);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var order = await _orderService.GetOrderDetailAsync(id, userId);
            if (order == null) return NotFound();

            int step = order.Status switch
            {
                OrderStatus.Processing => 1,
                OrderStatus.Confirmed  => 2,
                OrderStatus.Shipped    => 3,
                OrderStatus.Delivered  => 4,
                _ => 0
            };
            return View(new OrderDetailViewModel { Order = order, TrackingStep = step });
        }

        // ── CHECKOUT ───────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cart = await _cartService.GetCartAsync(userId);
            if (!cart.Items.Any())
            {
                TempData["Warning"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var (date, window) = _orderService.CalculateDelivery();
            return View(new CheckoutViewModel
            {
                Cart = cart,
                EstimatedDelivery = date,
                DeliveryTimeWindow = window
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cart = await _cartService.GetCartAsync(userId);
            model.Cart = cart;

            if (!ModelState.IsValid)
            {
                var (d, w) = _orderService.CalculateDelivery();
                model.EstimatedDelivery = d;
                model.DeliveryTimeWindow = w;
                return View(model);
            }

            var order = await _orderService.PlaceOrderAsync(userId, model);
            TempData["OrderId"] = order.Id;
            TempData["OrderNumber"] = order.OrderNumber;
            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var order = await _orderService.GetOrderDetailAsync(id, userId);
            if (order == null) return NotFound();
            return View(order);
        }
    }
}
