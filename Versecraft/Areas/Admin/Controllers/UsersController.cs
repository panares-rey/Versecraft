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
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;

        public UsersController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var vmList = new List<AdminUserViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                var orderCount = await _db.Orders.CountAsync(o => o.UserId == u.Id);
                vmList.Add(new AdminUserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName ?? "",
                    Email = u.Email ?? "",
                    FullName = u.FullName,
                    JoinedAt = u.JoinedAt,
                    Roles = roles,
                    OrderCount = orderCount
                });
            }

            return View(vmList.OrderByDescending(u => u.JoinedAt));
        }
    }
}
