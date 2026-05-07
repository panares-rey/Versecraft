using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Versecraft.Data;
using Versecraft.Models;
using Versecraft.Services;
using Versecraft.ViewModels;

namespace Versecraft.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IImageService _imageService;

        public ProductsController(ApplicationDbContext db, IImageService imageService)
        {
            _db = db;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create() => View(new AdminProductViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminProductViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string? imagePath = null;
            if (model.AuthorImage != null)
                imagePath = await _imageService.SaveImageAsync(model.AuthorImage, "authors");

            _db.Products.Add(new Product
            {
                Title = model.Title,
                Type = model.Type,
                AuthorName = model.AuthorName,
                AuthorDates = model.AuthorDates,
                Description = model.Description,
                Price = model.Price,
                AuthorImagePath = imagePath,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = $"\"{model.Title}\" has been added.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            return View(new AdminProductViewModel
            {
                Id = p.Id, Title = p.Title, Type = p.Type,
                AuthorName = p.AuthorName, AuthorDates = p.AuthorDates,
                Description = p.Description, Price = p.Price,
                AuthorImagePath = p.AuthorImagePath, IsActive = p.IsActive
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminProductViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            if (model.AuthorImage != null)
            {
                _imageService.DeleteImage(p.AuthorImagePath);
                p.AuthorImagePath = await _imageService.SaveImageAsync(model.AuthorImage, "authors");
            }

            p.Title = model.Title;
            p.Type = model.Type;
            p.AuthorName = model.AuthorName;
            p.AuthorDates = model.AuthorDates;
            p.Description = model.Description;
            p.Price = model.Price;
            p.IsActive = model.IsActive;
            p.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            TempData["Success"] = $"\"{p.Title}\" has been updated.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p != null)
            {
                _imageService.DeleteImage(p.AuthorImagePath);
                _db.Products.Remove(p);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"\"{p.Title}\" has been deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
