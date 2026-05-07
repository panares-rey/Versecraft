using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Versecraft.Data;
using Versecraft.Models;
using Versecraft.Services;
using Versecraft.ViewModels;

namespace Versecraft.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ICartService _cartService;

        public HomeController(ApplicationDbContext db, ICartService cartService)
        {
            _db = db;
            _cartService = cartService;
        }

        public async Task<IActionResult> Index(string? search, string? filter)
        {
            var query = _db.Products.Where(p => p.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Title.Contains(search) || p.AuthorName.Contains(search));

            if (!string.IsNullOrWhiteSpace(filter) && Enum.TryParse<ProductType>(filter, true, out var type))
                query = query.Where(p => p.Type == type);

            var products = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                ViewBag.CartCount = await _cartService.GetCartCountAsync(userId);
            }

            return View(new ProductIndexViewModel
            {
                Products = products,
                SearchQuery = search,
                Filter = filter,
                TotalCount = products.Count
            });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
