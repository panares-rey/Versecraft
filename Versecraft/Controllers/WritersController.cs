using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Versecraft.Data;
using Versecraft.Models;

namespace Versecraft.Controllers
{
    public class WritersController : Controller
    {
        private readonly ApplicationDbContext _db;

        public WritersController(ApplicationDbContext db)
        {
            _db = db;
        }

        // /Writers — list all unique authors
        public async Task<IActionResult> Index()
        {
            var products = await _db.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.AuthorName)
                .ToListAsync();

            // Group by author name
            var writers = products
                .GroupBy(p => p.AuthorName)
                .Select(g => new WriterGroup
                {
                    AuthorName = g.Key,
                    AuthorDates = g.First().AuthorDates,
                    AuthorImagePath = g.First().AuthorImagePath,
                    Works = g.ToList()
                })
                .ToList();

            return View(writers);
        }

        // /Writers/Detail/Edgar-Allan-Poe — single writer page
        public async Task<IActionResult> Detail(string name)
        {
            if (string.IsNullOrEmpty(name)) return NotFound();

            var decodedName = Uri.UnescapeDataString(name).Replace("-", " ");

            var works = await _db.Products
                .Where(p => p.IsActive && p.AuthorName == decodedName)
                .OrderBy(p => p.CreatedAt)
                .ToListAsync();

            if (!works.Any()) return NotFound();

            var writer = new WriterGroup
            {
                AuthorName = works.First().AuthorName,
                AuthorDates = works.First().AuthorDates,
                AuthorImagePath = works.First().AuthorImagePath,
                Works = works
            };

            return View(writer);
        }
    }

    // ViewModel for grouping works by author
    public class WriterGroup
    {
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorDates { get; set; }
        public string? AuthorImagePath { get; set; }
        public List<Product> Works { get; set; } = new();
    }
}
