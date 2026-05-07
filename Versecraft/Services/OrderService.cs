using Microsoft.EntityFrameworkCore;
using Versecraft.Data;
using Versecraft.Models;
using Versecraft.ViewModels;

namespace Versecraft.Services
{
    public interface IOrderService
    {
        Task<Order> PlaceOrderAsync(string userId, CheckoutViewModel model);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<Order?> GetOrderDetailAsync(int orderId, string userId);
        (DateTime date, string window) CalculateDelivery();
    }

    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;
        private readonly ICartService _cartService;

        public OrderService(ApplicationDbContext db, ICartService cartService)
        {
            _db = db;
            _cartService = cartService;
        }

        public (DateTime date, string window) CalculateDelivery()
        {
            var rand = new Random();
            var daysToAdd = rand.Next(3, 7);
            var deliveryDate = DateTime.UtcNow.AddDays(daysToAdd);
            string[] windows = { "9:00 AM – 12:00 PM", "1:00 PM – 5:00 PM", "10:00 AM – 2:00 PM" };
            return (deliveryDate, windows[rand.Next(windows.Length)]);
        }

        public async Task<Order> PlaceOrderAsync(string userId, CheckoutViewModel model)
        {
            var cart = await _db.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId)
                ?? throw new InvalidOperationException("Cart not found.");

            if (!cart.Items.Any())
                throw new InvalidOperationException("Cart is empty.");

            var (deliveryDate, window) = CalculateDelivery();
            var orderNumber = "ORD-" + DateTime.UtcNow.Ticks.ToString().Substring(10);

            var order = new Order
            {
                OrderNumber = orderNumber,
                UserId = userId,
                Status = OrderStatus.Processing,
                PaymentMethod = model.PaymentMethod,
                RecipientName = model.RecipientName,
                DeliveryAddress = model.DeliveryAddress,
                City = model.City,
                ZipCode = model.ZipCode,
                PhoneNumber = model.PhoneNumber,
                TotalAmount = cart.Items.Sum(i => i.Product.Price * i.Quantity),
                PlacedAt = DateTime.UtcNow,
                EstimatedDelivery = deliveryDate,
                DeliveryTimeWindow = window,
                Items = cart.Items.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    ProductTitle = ci.Product.Title,
                    AuthorName = ci.Product.AuthorName,
                    UnitPrice = ci.Product.Price,
                    Quantity = ci.Quantity
                }).ToList()
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await _cartService.ClearCartAsync(userId);

            return order;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.PlacedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderDetailAsync(int orderId, string userId)
        {
            return await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        }
    }
}
