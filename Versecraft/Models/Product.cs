using System.ComponentModel.DataAnnotations;

namespace Versecraft.Models
{
    public enum ProductType { Poem, Poet, Anthology }

    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public ProductType Type { get; set; }

        [Required, MaxLength(200)]
        public string AuthorName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AuthorDates { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        public string? AuthorImagePath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
