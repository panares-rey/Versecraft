using System.ComponentModel.DataAnnotations;
using Versecraft.Models;

namespace Versecraft.ViewModels
{
    // ── Products ──────────────────────────────────────────────────────────
    public class ProductIndexViewModel
    {
        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();
        public string? SearchQuery { get; set; }
        public string? Filter { get; set; }
        public int TotalCount { get; set; }
    }

    // ── Cart ─────────────────────────────────────────────────────────────
    public class CartViewModel
    {
        public IEnumerable<CartItem> Items { get; set; } = Enumerable.Empty<CartItem>();
        public decimal Total => Items.Sum(i => i.Product.Price * i.Quantity);
        public int ItemCount => Items.Sum(i => i.Quantity);
    }

    // ── Checkout ─────────────────────────────────────────────────────────
    public class CheckoutViewModel
    {
        [Required, MaxLength(200)]
        [Display(Name = "Full Name")]
        public string RecipientName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        [Display(Name = "ZIP Code")]
        public string ZipCode { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; }

        // For card payment
        [MaxLength(19)]
        public string? CardNumber { get; set; }

        [MaxLength(5)]
        public string? CardExpiry { get; set; }

        [MaxLength(3)]
        public string? CardCvv { get; set; }

        // Cart summary (populated from service, not form)
        public CartViewModel? Cart { get; set; }
        public DateTime EstimatedDelivery { get; set; }
        public string? DeliveryTimeWindow { get; set; }
    }

    // ── Orders ────────────────────────────────────────────────────────────
    public class OrderDetailViewModel
    {
        public Order Order { get; set; } = null!;
        public int TrackingStep { get; set; }
    }

    // ── Admin ─────────────────────────────────────────────────────────────
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public IEnumerable<Order> RecentOrders { get; set; } = Enumerable.Empty<Order>();
    }

    public class AdminProductViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public ProductType Type { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Author Name")]
        public string AuthorName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Display(Name = "Author Dates (e.g. 1809–1849)")]
        public string? AuthorDates { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, 999999, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        public string? AuthorImagePath { get; set; }
        public IFormFile? AuthorImage { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public DateTime JoinedAt { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
        public int OrderCount { get; set; }
    }
}
