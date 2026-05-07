using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Versecraft.Data;
using Versecraft.Models;
using Versecraft.ViewModels;

namespace Versecraft.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalProducts = await _db.Products.CountAsync(p => p.IsActive),
                TotalOrders = await _db.Orders.CountAsync(),
                TotalUsers = (await _userManager.GetUsersInRoleAsync("User")).Count,
                TotalRevenue = await _db.Orders
                    .Where(o => o.Status != OrderStatus.Cancelled)
                    .SumAsync(o => o.TotalAmount),
                RecentOrders = await _db.Orders
                    .Include(o => o.User)
                    .Include(o => o.Items)
                    .OrderByDescending(o => o.PlacedAt)
                    .Take(8)
                    .ToListAsync()
            };
            return View(vm);
        }
    }
}
