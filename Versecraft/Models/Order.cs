using System.ComponentModel.DataAnnotations;

namespace Versecraft.Models
{
    public enum OrderStatus { Processing, Confirmed, Shipped, Delivered, Cancelled }
    public enum PaymentMethod { CashOnDelivery, GCash, CreditCard, Maya }

    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = null!;

        public OrderStatus Status { get; set; } = OrderStatus.Processing;
        public PaymentMethod PaymentMethod { get; set; }

        // Delivery
        [Required, MaxLength(200)]
        public string RecipientName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string ZipCode { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EstimatedDelivery { get; set; }
        public string? DeliveryTimeWindow { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        // Snapshot of price at time of purchase
        public string ProductTitle { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
